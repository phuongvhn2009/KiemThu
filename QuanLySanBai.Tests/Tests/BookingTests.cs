using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Booking")]
public sealed class BookingTests : BaseTest
{
    [Test, Category("Smoke")]
    [Description("Dat khung gio trong (ngay mai+) bang TAI_QUAY, kiem tra trang thai/gia/dem nguoc va huy don sach")]
    [TestMeta(
        maTc: "BOOK_01",
        module: "Đặt sân",
        useCase: "UC04 - Đặt sân tại quầy & hủy đơn giữ chỗ",
        testType: "Positive",
        priority: "P0",
        precondition: "Đã đăng nhập Khách hàng; có ít nhất 1 sân còn khung trống từ ngày mai",
        steps: "1. Mở /Courts?date=ngày mai\n2. Mở chi tiết sân có khung trống\n3. Chọn khung trống, chọn TAI_QUAY và xác nhận\n4. Kiểm tra thông báo, trạng thái 'Chờ thanh toán', #countdown, giá/cọc\n5. Hủy đơn và xác nhận trạng thái 'Đã hủy'",
        testData: "Ngày mai (UTC+7), phương thức TAI_QUAY, tự tìm khung trống",
        expectedResult: "Tạo đơn thành công ('Chờ thanh toán', có #countdown, khớp giá/cọc) và hủy đơn về 'Đã hủy'",
        requirement: "Chức năng Đặt sân tại quầy và Hủy đơn")]
    public void BOOK_01_DatSanTaiQuayVaHuyDon_ThanhCong()
    {
        LoginWithCachedSession(DemoRole.Customer);

        var targetDate = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        courtsPage.MoTrang(targetDate);
        var courts = courtsPage.LayDanhSachSan();
        if (courts.Count == 0)
            Assert.Ignore($"Khong co san con khung trong cho ngay {targetDate:yyyy-MM-dd}.");

        CourtDetailsPage? detailsPage = null;
        OpenSlotInfo? chosenSlot = null;
        foreach (var court in courts)
        {
            var url = court.DetailsHref.Contains("date=", StringComparison.OrdinalIgnoreCase)
                ? court.DetailsHref
                : $"{court.DetailsHref}?date={targetDate:yyyy-MM-dd}";
            var candidate = new CourtDetailsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(url);
            var openSlots = candidate.LayCacKhungTrongCoTheDat();
            if (openSlots.Count > 0)
            {
                detailsPage = candidate;
                chosenSlot = candidate.MoModalDatKhungTrongDauTien();
                break;
            }
        }

        if (detailsPage is null || chosenSlot is null)
            Assert.Ignore($"Khong tim thay khung gio trong nao cho ngay {targetDate:yyyy-MM-dd}.");

        CaptureStep("01_booking_modal");
        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_01");
        var orderId = orderPage.LayOrderIdTuUrl();
        TrackBookingForCleanup(orderId);

        var successMsg = orderPage.LayThongBaoThanhCong();
        CaptureStep("02_booking_created");

        Assert.That(orderId, Is.GreaterThan(0), "URL phai chua ID don dat san.");
        Assert.That(successMsg, Does.Contain("Đặt giữ chỗ thành công"), "Phai hien thong bao dat giu cho thanh cong.");
        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Chờ thanh toán"));
        Assert.That(orderPage.CoDemNguoc(), Is.True, "Don CHO_THANH_TOAN phai hien bo dem nguoc #countdown.");

        var bodyText = orderPage.LayNoiDungChinh();
        Assert.That(bodyText, Does.Contain($"{chosenSlot.Price:N0} đ"), "Tong tien don phai khop gia lich san.");
        Assert.That(bodyText, Does.Contain($"{chosenSlot.Deposit:N0} đ"), "Tien coc phai khop coc lich san.");

        orderPage.HuyDonChuaThuTien("AUTOTEST BOOK_01 huy don sau kiem tra");
        MarkBookingCleaned(orderId);
        CaptureStep("03_booking_cancelled");

        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Đã hủy"), "Don phai chuyen sang trang thai Da huy.");
        SetActualResult($"Tạo đơn #{orderId} ({chosenSlot.TimeRange}, {chosenSlot.Price:N0} đ) -> Chờ thanh toán -> Đã hủy sạch.");
    }
}

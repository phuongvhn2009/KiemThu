using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Booking")]
public sealed class BookingTests : BaseTest
{
    private (CourtDetailsPage DetailsPage, string DetailsUrl, OpenSlotInfo Slot) TimVaMoModalSanTrong(DateOnly targetDate)
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(targetDate);
        var courts = courtsPage.LayDanhSachSan();
        if (courts.Count == 0)
            Assert.Ignore($"Khong co san con khung trong cho ngay {targetDate:yyyy-MM-dd}.");

        foreach (var court in courts)
        {
            var url = court.DetailsHref.Contains("date=", StringComparison.OrdinalIgnoreCase)
                ? court.DetailsHref
                : $"{court.DetailsHref}?date={targetDate:yyyy-MM-dd}";
            var candidate = new CourtDetailsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(url);
            var openSlots = candidate.LayCacKhungTrongCoTheDat();
            if (openSlots.Count > 0)
            {
                var chosen = candidate.MoModalDatKhungTrongDauTien();
                return (candidate, url, chosen);
            }
        }

        Assert.Ignore($"Khong tim thay khung gio trong nao cho ngay {targetDate:yyyy-MM-dd}.");
        throw new InvalidOperationException();
    }

    [Test, Category("Smoke")]
    [Description("Dat khung gio trong (ngay mai+) bang TAI_QUAY, kiem tra trang thai/gia/dem nguoc va huy don sach")]
    [TestMeta("BOOK_01", "Đặt sân", "UC04 - Đặt sân tại quầy & hủy đơn giữ chỗ", "Positive", "P0",
        "Đã đăng nhập Khách hàng; có ít nhất 1 sân còn khung trống từ ngày mai",
        "1. Mở /Courts?date=ngày mai\n2. Chọn khung trống, chọn TAI_QUAY và xác nhận\n3. Kiểm tra thông báo, 'Chờ thanh toán', #countdown, giá/cọc\n4. Hủy đơn về 'Đã hủy'",
        "Ngày mai (UTC+7), TAI_QUAY",
        "Tạo đơn thành công ('Chờ thanh toán', #countdown, khớp giá/cọc) và hủy đơn về 'Đã hủy'",
        "Chức năng Đặt sân tại quầy")]
    public void BOOK_01_DatSanTaiQuayVaHuyDon_ThanhCong()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var (detailsPage, _, chosenSlot) = TimVaMoModalSanTrong(VietnamClock.Tomorrow);

        CaptureStep("01_booking_modal");
        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_01");
        var orderId = orderPage.LayOrderIdTuUrl();
        TrackBookingForCleanup(orderId);

        var successMsg = orderPage.LayThongBaoThanhCong();
        CaptureStep("02_booking_created");

        Assert.That(orderId, Is.GreaterThan(0));
        Assert.That(successMsg, Does.Contain("Đặt giữ chỗ thành công"));
        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Chờ thanh toán"));
        Assert.That(orderPage.CoDemNguoc(), Is.True);

        var bodyText = orderPage.LayNoiDungChinh();
        Assert.That(bodyText, Does.Contain($"{chosenSlot.Price:N0} đ"));
        Assert.That(bodyText, Does.Contain($"{chosenSlot.Deposit:N0} đ"));

        orderPage.HuyDonChuaThuTien("AUTOTEST BOOK_01 huy don sau kiem tra");
        MarkBookingCleaned(orderId);
        CaptureStep("03_booking_cancelled");

        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Đã hủy"));
        SetActualResult($"Tạo đơn #{orderId} ({chosenSlot.TimeRange}, {chosenSlot.Price:N0} đ) -> Chờ thanh toán -> Đã hủy sạch.");
    }

    [Test]
    [Description("Don vua tao xuat hien trong /Bookings (Don cua toi) voi dung ma don va trang thai")]
    [TestMeta("BOOK_02", "Đặt sân", "UC04 - Hiển thị đơn trong Đơn của tôi", "Positive", "P1",
        "Đã đăng nhập Khách hàng",
        "1. Tạo đơn TAI_QUAY\n2. Mở /Bookings\n3. Kiểm tra mã đơn xuất hiện trong danh sách",
        "Đơn TAI_QUAY ngày mai",
        "Đơn xuất hiện trong /Bookings với đúng mã đặt sân (TearDown tự hủy đơn)",
        "Chức năng Danh sách đơn của tôi")]
    public void BOOK_02_DonVuaTao_XuatHienTrongDanhSachBookings()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var (detailsPage, _, _) = TimVaMoModalSanTrong(VietnamClock.Tomorrow);

        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_02");
        var orderId = orderPage.LayOrderIdTuUrl();
        var maDatSan = orderPage.LayMaDatSan();
        TrackBookingForCleanup(orderId);

        var bookingsPage = new BookingsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        Assert.That(bookingsPage.CoDonVoiMa(maDatSan), Is.True, $"Don '{maDatSan}' phai xuat hien trong /Bookings.");
        SetActualResult($"Đơn #{orderId} ({maDatSan}) hiển thị đúng trong /Bookings (hủy tự động trong TearDown).");
    }

    [Test]
    [Description("Khung gio vua dat khong the dat lai duoc va chuyen sang trang thai Don cua ban")]
    [TestMeta("BOOK_03", "Đặt sân", "UC04 - Khung đã đặt không đặt lại được", "Negative", "P1",
        "Đã đăng nhập Khách hàng",
        "1. Đặt 1 khung trống TAI_QUAY\n2. Mở lại trang chi tiết sân ngày đó\n3. Kiểm tra khung đã chuyển sang .is-mine và không còn nút đặt",
        "Khung giờ vừa đặt",
        "Khung vừa đặt hiển thị .slot-card.is-mine, không còn [data-open-booking] cho khung đó",
        "Chức năng Chống đặt trùng khung giờ")]
    public void BOOK_03_KhungVuaDat_KhongDatLaiDuoc()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var (detailsPage, detailsUrl, chosenSlot) = TimVaMoModalSanTrong(VietnamClock.Tomorrow);

        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_03");
        TrackBookingForCleanup(orderPage.LayOrderIdTuUrl());

        detailsPage.MoTrang(detailsUrl);
        var stillOpen = detailsPage.LayCacKhungTrongCoTheDat().Any(s => s.SlotId == chosenSlot.SlotId);
        Assert.That(stillOpen, Is.False, $"Khung #{chosenSlot.SlotId} vua dat khong duoc phep dat lai.");
        Assert.That(detailsPage.DemKhungCuaToi(), Is.GreaterThan(0), "Phai hien the 'Don cua ban' (.is-mine).");

        SetActualResult($"Khung #{chosenSlot.SlotId} ({chosenSlot.TimeRange}) đã khóa đặt lại và hiện 'Đơn của bạn'.");
    }

    [Test, Category("Smoke")]
    [Description("Huy don chua thu tien (nhap ly do, xac nhan modal) chuyen sang Da huy va mo lai khung gio")]
    [TestMeta("BOOK_04", "Đặt sân", "UC04 - Hủy đơn và giải phóng khung giờ", "Positive", "P0",
        "Đã đăng nhập Khách hàng",
        "1. Tạo đơn TAI_QUAY\n2. Mở details.editor-section, nhập lý do, xác nhận #sbConfirmOk\n3. Quay lại lịch sân kiểm tra khung đã mở lại",
        "Lý do hủy 'AUTOTEST BOOK_04'",
        "Trạng thái đơn chuyển thành 'Đã hủy' và khung giờ mở lại cho phép đặt",
        "Chức năng Hủy đơn & giải phóng slot")]
    public void BOOK_04_HuyDonChuaThuTien_ChuyenDaHuyVaMoLaiKhung()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var (detailsPage, detailsUrl, chosenSlot) = TimVaMoModalSanTrong(VietnamClock.Tomorrow);

        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_04");
        var orderId = orderPage.LayOrderIdTuUrl();
        TrackBookingForCleanup(orderId);

        orderPage.HuyDonChuaThuTien("AUTOTEST BOOK_04 huy va kiem tra mo lai khung");
        MarkBookingCleaned(orderId);
        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Đã hủy"));

        detailsPage.MoTrang(detailsUrl);
        var reopened = detailsPage.LayCacKhungTrongCoTheDat().Any(s => s.SlotId == chosenSlot.SlotId);
        Assert.That(reopened, Is.True, $"Khung #{chosenSlot.SlotId} phai mo lai sau khi huy don.");
        SetActualResult($"Đã hủy đơn #{orderId} -> 'Đã hủy' và xác nhận khung #{chosenSlot.SlotId} mở lại.");
    }

    [Test]
    [Description("Bam 'Huy' o modal xac nhan #sbConfirmModal giu nguyen don Cho thanh toan")]
    [TestMeta("BOOK_05", "Đặt sân", "UC04 - Hủy thao tác trên modal xác nhận", "Negative", "P1",
        "Đã đăng nhập Khách hàng",
        "1. Tạo đơn TAI_QUAY\n2. Bấm Hủy đơn -> trên #sbConfirmModal bấm 'Hủy'\n3. Kiểm tra đơn vẫn giữ trạng thái 'Chờ thanh toán'",
        "Bấm nút Hủy trên modal xác nhận",
        "Modal đóng lại, đơn vẫn giữ nguyên 'Chờ thanh toán' (TearDown tự hủy đơn sau test)",
        "Chức năng Xác nhận modal trước khi hủy")]
    public void BOOK_05_BamHuyTrenModalXacNhan_DonGiuNguyen()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var (detailsPage, _, _) = TimVaMoModalSanTrong(VietnamClock.Tomorrow);

        var orderPage = detailsPage.ChonTaiQuayVaXacNhan("AUTOTEST BOOK_05");
        var orderId = orderPage.LayOrderIdTuUrl();
        TrackBookingForCleanup(orderId);

        orderPage.BamHuyTrenModalXacNhan("AUTOTEST BOOK_05 khong xac nhan");
        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Chờ thanh toán"),
            "Khi bam Huy tren modal xac nhan, don phai giu nguyen trang thai Cho thanh toan.");
        SetActualResult($"Bấm Hủy trên modal giữ nguyên đơn #{orderId} ở 'Chờ thanh toán' (đã dọn trong TearDown).");
    }

    [Test]
    [Description("Dat san nhanh tu #quickBookForm tren /Courts?date=ngay mai voi TAI_QUAY")]
    [TestMeta("BOOK_06", "Đặt sân", "UC04 - Đặt sân nhanh trên trang Tìm sân", "Positive", "P2",
        "Đã đăng nhập Khách hàng; có sân còn khung trống ngày mai trên bảng chọn nhanh",
        "1. Mở /Courts?date=ngày mai\n2. Chọn phương thức TAI_QUAY trong #quickBookForm và bấm Tạo đơn giữ chỗ\n3. Kiểm tra trang chi tiết đơn",
        "date = Today + 1, PaymentChoice = TAI_QUAY",
        "Redirect /Bookings/Details/{id}, trạng thái 'Chờ thanh toán' (TearDown hủy đơn)",
        "Chức năng Đặt sân nhanh (#quickBookForm)")]
    public void BOOK_06_DatSanNhanhBangQuickBookForm_TaiQuayThanhCong()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var tomorrow = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(tomorrow);

        if (!courtsPage.CoFormDatNhanh())
        {
            var cards = courtsPage.LayDanhSachSan();
            for (int i = 1; i < Math.Min(cards.Count, 6) && !courtsPage.CoFormDatNhanh(); i++)
            {
                var idStr = cards[i].DetailsHref.Split('/').Last().Split('?').First();
                courtsPage.MoTrangVoiQuery($"?date={tomorrow:yyyy-MM-dd}&selectedCourtId={idStr}");
            }
        }

        if (!courtsPage.CoFormDatNhanh())
            Assert.Ignore($"Khong tim thay san co #quickBookForm cho ngay {tomorrow:yyyy-MM-dd}.");

        var orderPage = courtsPage.DatNhanhTaiQuay("AUTOTEST BOOK_06 quick book");
        var orderId = orderPage.LayOrderIdTuUrl();
        TrackBookingForCleanup(orderId);

        Assert.That(orderId, Is.GreaterThan(0));
        Assert.That(orderPage.LayTrangThaiDon(), Is.EqualTo("Chờ thanh toán"));
        SetActualResult($"Đặt nhanh qua #quickBookForm tạo đơn #{orderId} ('Chờ thanh toán', đã dọn trong TearDown).");
    }
}

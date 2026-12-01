using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("CourtDetails")]
public sealed class CourtDetailsTests : BaseTest
{
    [Test, Category("Smoke"), Category("CI")]
    [Description("Mo chi tiet san tu danh sach /Courts hien thi dung ten san, dia chi va lich khung gio")]
    [TestMeta("COURT_01", "Chi tiết sân", "UC02 - Xem chi tiết sân", "Positive", "P0",
        "Có ít nhất 1 sân trên /Courts",
        "1. Mở /Courts\n2. Bấm 'Xem lịch và đặt sân' sân đầu tiên",
        "Sân đầu tiên trong danh sách công khai",
        "URL /Courts/Details/{id}, hiển thị đúng tên sân, địa chỉ và danh sách khung giờ",
        "Chức năng Chi tiết sân — Thông tin và lịch")]
    public void COURT_01_MoChiTietSanTuDanhSach_HienThiDungThongTin()
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        var first = courtsPage.LayDanhSachSan().First();
        var detailsPage = courtsPage.MoChiTietSanDauTien(VietnamClock.Tomorrow);

        Assert.That(detailsPage.Url, Does.Contain("/Courts/Details/"));
        Assert.That(first.TenSan, Does.Contain(detailsPage.LayTenSan()).IgnoreCase);
        Assert.That(detailsPage.LayDiaChiCoSo(), Is.Not.Empty);
        Assert.That(detailsPage.DemTongSoKhung(), Is.GreaterThan(0), "Trang chi tiet san phai hien thi khung gio.");

        SetActualResult($"Mở '{detailsPage.LayTenSan()}', có {detailsPage.DemTongSoKhung()} khung giờ.");
    }

    [Test, Category("CI")]
    [Description("Doi ngay bang #datePicker sang ngay kia (Today+2), URL va lich cap nhat theo ngay moi")]
    [TestMeta("COURT_02", "Chi tiết sân", "UC02 - Đổi ngày xem lịch", "Positive", "P1",
        "Đang mở trang chi tiết sân",
        "1. Mở chi tiết sân ngày mai\n2. Đổi #datePicker sang Today+2",
        "date = Today + 2 (UTC+7)",
        "Form tự submit, URL có ?date=Today+2 và #datePicker hiển thị đúng ngày mới",
        "Chức năng Chi tiết sân — Đổi ngày")]
    public void COURT_02_DoiNgayBangDatePicker_CapNhatUrlVaLich()
    {
        var targetDate = VietnamClock.DaysFromToday(2);
        var detailsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .MoChiTietSanDauTien(VietnamClock.Tomorrow);

        detailsPage.DoiNgay(targetDate);

        Assert.That(detailsPage.Url, Does.Contain($"date={targetDate:yyyy-MM-dd}"));
        Assert.That(detailsPage.LayNgayDangChon(), Is.EqualTo(targetDate.ToString("yyyy-MM-dd")));
        SetActualResult($"Đổi #datePicker thành công sang {targetDate:yyyy-MM-dd}.");
    }

    [Test, Category("CI")]
    [Description("Xem lich ngay qua khu (Today-1) khong con khung nao dat duoc")]
    [TestMeta("COURT_03", "Chi tiết sân", "UC02 - Xem lịch ngày quá khứ", "Boundary", "P1",
        "Đang mở trang chi tiết sân",
        "1. Mở chi tiết sân với date = Today - 1",
        "date = Today - 1 (UTC+7)",
        "0 khung .slot-card.is-open và hiển thị banner không còn khung trống",
        "Chức năng Chi tiết sân — Biên ngày quá khứ")]
    public void COURT_03_XemLichNgayQuaKhu_KhongCoKhungDatDuoc()
    {
        var yesterday = VietnamClock.DaysFromToday(-1);
        var detailsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .MoChiTietSanDauTien(yesterday);

        Assert.That(detailsPage.Url, Does.Contain($"date={yesterday:yyyy-MM-dd}"));
        Assert.That(detailsPage.DemKhungTrong(), Is.EqualTo(0), "Ngay qua khu khong duoc co khung trong.");
        Assert.That(detailsPage.CoBannerHetKhungTrong(), Is.True, "Phai hien banner khong con khung trong.");
        SetActualResult($"Ngày quá khứ {yesterday:yyyy-MM-dd}: 0 khung trống, hiển thị banner thông báo.");
    }

    [Test, Category("CI")]
    [Description("Truy cap /Courts/Details/999999999 (ID khong ton tai) tra ve HTTP 404")]
    [TestMeta("COURT_04", "Chi tiết sân", "UC02 - ID sân không tồn tại", "Negative", "P1",
        "Web hoạt động",
        "1. Gọi HTTP GET /Courts/Details/999999999",
        "id = 999999999",
        "HTTP 404 NotFound",
        "Chức năng Chi tiết sân — Xử lý ID không tồn tại")]
    public void COURT_04_IdSanKhongTonTai_TraVeHttp404()
    {
        var url = Config.BaseUrl.TrimEnd('/') + "/Courts/Details/999999999";
        var res = HttpProbe.Get(url, timeoutSeconds: Config.TimeoutSeconds);
        Assert.That(res.StatusCode, Is.EqualTo(404), "ID san khong ton tai phai tra HTTP 404.");

        new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        SetActualResult($"GET /Courts/Details/999999999 trả HTTP {res.StatusCode}.");
    }

    [Test, Category("CI")]
    [Description("Chon khung gio khac nhau tren bang nhanh #quickSlotPanel cap nhat gio, gia, coc khop")]
    [TestMeta("COURT_05", "Chi tiết sân", "UC02 - Chọn khung ở bảng nhanh", "Positive", "P1",
        "Có sân có >= 2 khung trống vào ngày mai trên /Courts?date=ngày mai",
        "1. Mở /Courts?date=ngày mai\n2. Tìm sân có >= 2 khung trống trên #quickSlotPanel\n3. Bấm khung thứ 2 và so sánh #qsTime, #qsPrice, #qsDeposit",
        "date = Today + 1",
        "#qsTime, #qsPrice, #qsDeposit cập nhật đúng theo data-* của dòng được chọn",
        "Chức năng Bảng chọn nhanh khung giờ")]
    public void COURT_05_ChonKhungOBangNhanh_GioGiaCocCapNhatKhop()
    {
        var tomorrow = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(tomorrow);
        var slots = courtsPage.LayCacKhungBangNhanh();

        if (slots.Count < 2)
        {
            // Thu chuyen sang san tiep theo neu san dau chi co 1 khung
            var cards = courtsPage.LayDanhSachSan();
            for (int i = 1; i < Math.Min(cards.Count, 5) && slots.Count < 2; i++)
            {
                var href = cards[i].DetailsHref;
                var idStr = href.Split('/').Last().Split('?').First();
                courtsPage.MoTrangVoiQuery($"?date={tomorrow:yyyy-MM-dd}&selectedCourtId={idStr}");
                slots = courtsPage.LayCacKhungBangNhanh();
            }
        }

        if (slots.Count < 2)
            Assert.Ignore($"Khong co san nao co >= 2 khung trong cho ngay {tomorrow:yyyy-MM-dd} de kiem tra chuyen khung.");

        var second = slots[1];
        courtsPage.ChonKhungBangNhanh(second.SlotId);

        Assert.That(courtsPage.LayGioBangNhanh(), Is.EqualTo(second.TimeText));
        Assert.That(courtsPage.LayGiaBangNhanh().Replace(".", "").Replace(",", ""), Does.Contain(((long)Math.Round(second.Price)).ToString()));
        Assert.That(courtsPage.LayCocBangNhanh().Replace(".", "").Replace(",", ""), Does.Contain(((long)Math.Round(second.Deposit)).ToString()));

        SetActualResult($"Chọn khung #{second.SlotId} ({second.TimeText}): giá {courtsPage.LayGiaBangNhanh()}, cọc {courtsPage.LayCocBangNhanh()}.");
    }

    [Test]
    [Description("Chua dang nhap bam 'Dang nhap de dat san', dang nhap xong quay lai dung trang chi tiet san")]
    [TestMeta("COURT_06", "Chi tiết sân", "UC02 - Đăng nhập quay lại ReturnUrl", "Positive", "P1",
        "Chưa đăng nhập; có tài khoản khách hàng demo trong appsettings.local.json",
        "1. Mở chi tiết sân ngày mai có khung trống\n2. Bấm 'Đăng nhập để đặt sân'\n3. Đăng nhập (qua AuthRateLimiter)",
        "Tài khoản khách hàng demo",
        "Sau đăng nhập tự chuyển về đúng /Courts/Details/{id}?date=...",
        "Chức năng Điều hướng ReturnUrl khi đặt sân")]
    public void COURT_06_ChuaDangNhapBamDatSan_DangNhapXongQuayLaiDungTrang()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var tomorrow = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(tomorrow);
        var detailsPage = courtsPage.MoChiTietSanDauTien(tomorrow);
        var expectedUrlPath = new Uri(detailsPage.Url).PathAndQuery;

        Assert.That(detailsPage.LayTextNutDangNhapTrenKhungTrong(), Does.Contain("Đăng nhập để đặt sân"));
        Assert.That(detailsPage.LayHrefDangNhapTrenKhungTrong(), Does.Contain("returnUrl=").IgnoreCase);

        var loginPage = detailsPage.BamDangNhapDeDatSan();
        loginPage.DangNhap(cred.Login, cred.Password);

        Assert.That(loginPage.DaDangNhap(), Is.True);
        Assert.That(new Uri(Driver.Url).PathAndQuery, Is.EqualTo(expectedUrlPath),
            "Dang nhap xong phai quay lai dung trang chi tiet san ban dau.");
        SetActualResult($"Đăng nhập xong quay lại đúng {expectedUrlPath}.");
    }

    [Test, Category("CI")]
    [Description("Mo thu vien anh Lightbox va mo rong chinh sach huy/doi tren trang chi tiet san")]
    [TestMeta("COURT_07", "Chi tiết sân", "UC02 - Xem ảnh Lightbox & chính sách hủy/đổi", "Positive", "P2",
        "Đang mở trang chi tiết sân",
        "1. Bấm #courtGalleryZoomTrigger mở lightbox rồi đóng\n2. Mở details.config-section xem chính sách",
        "Sân đầu tiên trong danh sách",
        "Lightbox mở và đóng được; mục chính sách hiển thị nội dung",
        "Chức năng Chi tiết sân — Lightbox & Chính sách")]
    public void COURT_07_MoLightboxAnhVaChinhSachHuyDoi_HoatDongDung()
    {
        var detailsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .MoChiTietSanDauTien(VietnamClock.Tomorrow);

        Assert.That(detailsPage.MoVaDongLightboxAnh(), Is.True, "Lightbox anh san phai mo va dong duoc.");
        var policyText = detailsPage.MoChinhSachHuyDoi();
        Assert.That(policyText, Does.Contain("Chính sách").IgnoreCase);

        SetActualResult("Lightbox mở/đóng OK; chính sách hủy/đổi hiển thị đầy đủ.");
    }
}

using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Search")]
public sealed class SearchCourtsTests : BaseTest
{
    public static IEnumerable<TestCaseData> DanhSachLocKhuVuc()
    {
        var areas = DatabaseTestDataReader.LoadSearchAreaCases();
        foreach (var item in areas)
        {
            var maTc = item.ExpectHasData ? "SEARCH_03" : "SEARCH_04";
            var tc = new TestCaseData(item.Keyword, item.ExpectHasData, item.GhiChu)
                .SetName($"{maTc}_LocKhuVuc_{(item.ExpectHasData ? "CoSan" : "KhongTonTai")}")
                .SetDescription(item.GhiChu)
                .SetCategory("CI")
                .SetProperty(TestMetaAttribute.KeyMaTc, maTc)
                .SetProperty(TestMetaAttribute.KeyModule, "Tìm sân")
                .SetProperty(TestMetaAttribute.KeyUseCase, "UC01 - Lọc sân theo khu vực")
                .SetProperty(TestMetaAttribute.KeyTestType, item.ExpectHasData ? "Positive" : "Negative")
                .SetProperty(TestMetaAttribute.KeyPriority, "P1")
                .SetProperty(TestMetaAttribute.KeyPrecondition, "Web hoạt động, mở /Courts")
                .SetProperty(TestMetaAttribute.KeySteps, "1. Mở /Courts\n2. Nhập khu vực và bấm Tìm sân")
                .SetProperty(TestMetaAttribute.KeyTestData, $"area={item.Keyword}")
                .SetProperty(TestMetaAttribute.KeyExpected, item.ExpectHasData
                    ? "Có >= 1 sân và mọi địa chỉ chứa từ khóa"
                    : "0 sân, hiện .empty-state 'Không có sân phù hợp'")
                .SetProperty(TestMetaAttribute.KeyRequirement, "Chức năng Tìm sân — Lọc khu vực");
            yield return tc;
        }
    }

    [Test, Category("Smoke"), Category("CI")]
    [Description("Mo /Courts hien thi danh sach san cong khai gom ten, dia chi va link xem lich")]
    [TestMeta("SEARCH_01", "Tìm sân", "UC01 - Xem danh sách sân công khai", "Positive", "P0",
        "Web đang hoạt động, có ít nhất 1 sân đã duyệt",
        "1. Mở /Courts\n2. Đọc danh sách thẻ sân",
        "URL /Courts (không bộ lọc)",
        "Có >= 1 thẻ sân; mỗi thẻ có tên sân, địa chỉ và link /Courts/Details/{id}",
        "Chức năng Tìm sân — Danh sách sân công khai")]
    public void SEARCH_01_MoTrangTimSan_HienThiDanhSachSanDayDu()
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        var danhSach = courtsPage.LayDanhSachSan();

        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(danhSach, Is.Not.Empty, "Trang /Courts phai hien thi it nhat 1 san.");

        foreach (var san in danhSach)
        {
            Assert.That(san.TenSan, Is.Not.Empty, "The san phai co ten.");
            Assert.That(san.DiaChi, Is.Not.Empty, "The san phai co dia chi.");
            Assert.That(san.DetailsHref, Does.Contain("/Courts/Details/"), "The san phai co link Xem lich va dat san.");
        }

        SetActualResult($"Hiển thị {danhSach.Count} sân công khai hợp lệ, đủ tên, địa chỉ và link chi tiết.");
    }

    [Test, Category("CI")]
    [Description("Loc theo tung mon the thao tu SQLite va kiem tra chip active cung ket qua san")]
    [TestMeta("SEARCH_02", "Tìm sân", "UC01 - Lọc theo môn thể thao", "Positive", "P1",
        "Web hoạt động, có dữ liệu môn trong SQLite",
        "1. Mở /Courts\n2. Lần lượt chọn từng môn từ SQLite và bấm Tìm sân",
        "SQLite SearchSportCases (Bóng đá, Cầu lông, Tennis)",
        "URL chứa sportId, chip môn tương ứng active, mọi sân đúng môn hoặc hiện empty-state",
        "Chức năng Tìm sân — Lọc theo môn")]
    public void SEARCH_02_LocTheoTungMonTheThao_KetQuaDungMon()
    {
        var sports = DatabaseTestDataReader.LoadSearchSportCases();
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        var summary = new List<string>();

        foreach (var s in sports)
        {
            courtsPage.MoTrang().LocSan(tenMon: s.SportName);
            Assert.That(courtsPage.Url, Does.Contain("sportId="), $"URL phai chua sportId khi loc mon {s.SportName}.");
            Assert.That(courtsPage.LayChipDangChon(), Is.EqualTo(s.SportName));

            var cards = courtsPage.LayDanhSachSan();
            if (cards.Count > 0)
            {
                foreach (var c in cards)
                    Assert.That(c.DiaChi, Does.Contain(s.SportName).IgnoreCase, $"San '{c.TenSan}' phai thuoc mon {s.SportName}.");
            }
            else
            {
                Assert.That(courtsPage.CoThongBaoKhongCoSan(), Is.True);
            }
            summary.Add($"{s.SportName}:{cards.Count}");
        }

        SetActualResult($"Đã lọc {sports.Count} môn từ SQLite: {string.Join(", ", summary)}.");
    }

    [TestCaseSource(nameof(DanhSachLocKhuVuc))]
    public void SEARCH_03_04_LocKhuVuc_TheoDuLieuSqlite(string keyword, bool expectHasData, string ghiChu)
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .LocSan(khuVuc: keyword);

        Assert.That(courtsPage.Url, Does.Contain("area="));
        Assert.That(courtsPage.LayGiaTriKhuVuc(), Is.EqualTo(keyword));

        var cards = courtsPage.LayDanhSachSan();
        if (expectHasData)
        {
            Assert.That(cards, Is.Not.Empty, $"Khu vuc '{keyword}' phai tra ve it nhat 1 san.");
            foreach (var c in cards)
                Assert.That(c.DiaChi, Does.Contain(keyword).IgnoreCase, $"Dia chi '{c.DiaChi}' phai chua '{keyword}'.");
            SetActualResult($"Lọc '{keyword}' trả về {cards.Count} sân đều khớp địa chỉ.");
        }
        else
        {
            Assert.That(cards, Is.Empty, $"Khu vuc '{keyword}' khong duoc tra ve san nao.");
            Assert.That(courtsPage.CoThongBaoKhongCoSan(), Is.True);
            Assert.That(courtsPage.LayNoiDungRong(), Does.Contain("Không có sân phù hợp"));
            SetActualResult($"Lọc '{keyword}' trả 0 sân và hiển thị 'Không có sân phù hợp'.");
        }
    }

    [Test, Category("CI")]
    [Description("Loc theo ngay mai (UTC+7) va kiem tra san tra ve con khung dat duoc")]
    [TestMeta("SEARCH_05", "Tìm sân", "UC01 - Lọc sân còn chỗ theo ngày", "Positive", "P1",
        "Có ít nhất 1 sân còn khung trống ngày mai (UTC+7)",
        "1. Mở /Courts\n2. Chọn ngày mai bằng JS + submit",
        "date = Today + 1 (UTC+7)",
        "URL chứa date=yyyy-MM-dd, #filterDate giữ ngày mai, bảng chọn nhanh có khung trống",
        "Chức năng Tìm sân — Lọc theo ngày")]
    public void SEARCH_05_LocTheoNgayMai_SanTraVeConKhungTrong()
    {
        var tomorrow = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .LocSan(ngay: tomorrow);

        Assert.That(courtsPage.Url, Does.Contain($"date={tomorrow:yyyy-MM-dd}"));
        Assert.That(courtsPage.LayGiaTriNgay(), Is.EqualTo(tomorrow.ToString("yyyy-MM-dd")));

        var cards = courtsPage.LayDanhSachSan();
        if (cards.Count == 0)
            Assert.Ignore($"Khong co san con khung trong cho ngay {tomorrow:yyyy-MM-dd}.");

        var quickSlots = courtsPage.LayCacKhungBangNhanh();
        Assert.That(quickSlots, Is.Not.Empty, "San tra ve khi loc theo ngay phai con khung gio dat duoc.");
        SetActualResult($"Ngày {tomorrow:yyyy-MM-dd}: {cards.Count} sân, sân đầu có {quickSlots.Count} khung trống.");
    }

    [Test, Category("CI")]
    [Description("Ket hop dong thoi loc Mon + Khu vuc + Ngay mai va giu gia tri tren form")]
    [TestMeta("SEARCH_06", "Tìm sân", "UC01 - Lọc kết hợp 3 tiêu chí", "Positive", "P1",
        "Web hoạt động",
        "1. Mở /Courts\n2. Chọn môn Cầu lông + khu vực Thủ Đức + ngày mai\n3. Bấm Tìm sân",
        "sport=Cầu lông, area=Thủ Đức, date=Today+1",
        "Form giữ đúng 3 giá trị; nếu có sân thì thỏa cả môn và khu vực",
        "Chức năng Tìm sân — Lọc kết hợp")]
    public void SEARCH_06_LocKetHopMonKhuVucNgay_GiuGiaTriVaDungKetQua()
    {
        var tomorrow = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .LocSan(tenMon: "Cầu lông", khuVuc: "Thủ Đức", ngay: tomorrow);

        Assert.That(courtsPage.LayMonDangChon(), Is.EqualTo("Cầu lông"));
        Assert.That(courtsPage.LayGiaTriKhuVuc(), Is.EqualTo("Thủ Đức"));
        Assert.That(courtsPage.LayGiaTriNgay(), Is.EqualTo(tomorrow.ToString("yyyy-MM-dd")));

        var cards = courtsPage.LayDanhSachSan();
        foreach (var c in cards)
        {
            Assert.That(c.DiaChi, Does.Contain("Thủ Đức").IgnoreCase);
            Assert.That(c.DiaChi, Does.Contain("Cầu lông").IgnoreCase);
        }

        SetActualResult($"Lọc kết hợp (Cầu lông + Thủ Đức + {tomorrow:yyyy-MM-dd}) giữ đủ 3 bộ lọc, trả {cards.Count} sân.");
    }

    [Test, Category("CI")]
    [Description("Da loc khu vuc Thu Duc roi bam chip mon va Xem khung gio phai giu nguyen bo loc")]
    [TestMeta("SEARCH_07", "Tìm sân", "UC01 - Giữ bộ lọc khi bấm chip / Xem khung giờ", "Positive", "P1",
        "Có >= 2 sân tại Thủ Đức",
        "1. Lọc area=Thủ Đức\n2. Bấm Xem khung giờ sân tiếp theo\n3. Bấm chip 'Tất cả môn'",
        "area=Thủ Đức",
        "Vẫn ở /Courts, giữ tham số area=Thủ Đức trên URL và #filterArea",
        "Chức năng Tìm sân — Giữ bộ lọc")]
    public void SEARCH_07_BamChipMonVaXemKhungGio_GiuNguyenBoLocKhuVuc()
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .LocSan(khuVuc: "Thủ Đức");

        courtsPage.BamXemKhungGioSanTiepTheo();
        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(courtsPage.LayGiaTriKhuVuc(), Is.EqualTo("Thủ Đức"));

        courtsPage.BamChipMon("Tất cả môn");
        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(courtsPage.LayGiaTriKhuVuc(), Is.EqualTo("Thủ Đức"));

        SetActualResult("Bấm Xem khung giờ và chip môn vẫn ở /Courts và giữ nguyên area='Thủ Đức'.");
    }

    [Test, Category("CI")]
    [Description("Tham so bien va sai kieu page=0, page=10001, sportId=abc phai tra HTTP 400")]
    [TestMeta("SEARCH_08", "Tìm sân", "UC01 - Kiểm tra biên tham số query", "Boundary", "P1",
        "Web hoạt động",
        "1. Gọi HTTP GET /Courts với từng query từ SQLite InvalidQueryCases",
        "page=0, page=10001, sportId=abc",
        "Mọi trường hợp trả HTTP 400 BadRequest",
        "Chức năng Tìm sân — Xử lý tham số biên")]
    public void SEARCH_08_ThamSoBienSaiKieu_TraVeHttp400()
    {
        var cases = DatabaseTestDataReader.LoadInvalidQueryCases();
        var results = new List<string>();
        foreach (var c in cases)
        {
            var url = Config.BaseUrl.TrimEnd('/') + "/Courts" + c.QueryString;
            var res = HttpProbe.Get(url, timeoutSeconds: Config.TimeoutSeconds);
            Assert.That(res.StatusCode, Is.EqualTo(c.ExpectedStatus), $"Query {c.QueryString} ({c.GhiChu}) phai tra {c.ExpectedStatus}.");
            results.Add($"{c.QueryString}->{res.StatusCode}");
        }

        // Mo trang /Courts de anh minh hoa khong trang
        new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        SetActualResult($"Kiểm chứng HTTP: {string.Join(", ", results)}.");
    }

    [Test, Category("CI")]
    [Description("Nhap chuoi SQLi va XSS vao o khu vuc khong gay loi 500 va khong thuc thi script")]
    [TestMeta("SEARCH_09", "Tìm sân", "UC01 - Chống SQLi & XSS ô tìm kiếm", "Security", "P1",
        "Web hoạt động",
        "1. Gửi HTTP GET và nhập trực tiếp chuỗi SQLi/XSS vào #filterArea",
        "SQLite SecurityInputCases (' OR 1=1 --, <script>alert(1)</script>)",
        "HTTP 200 (không 500), không bật alert JS, hiển thị .empty-state an toàn",
        "Bảo mật — Input sanitization tìm kiếm")]
    public void SEARCH_09_NhapChuoiSqlInjectionVaXss_KhongLoi500KhongChayScript()
    {
        var payloads = DatabaseTestDataReader.LoadSecurityInputCases();
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        foreach (var p in payloads)
        {
            var probe = HttpProbe.Get(Config.BaseUrl.TrimEnd('/') + "/Courts?area=" + Uri.EscapeDataString(p.Payload));
            Assert.That(probe.StatusCode, Is.EqualTo(200), $"Payload '{p.Payload}' khong duoc gay loi 500.");

            courtsPage.MoTrang().LocSan(khuVuc: p.Payload);
            Assert.That(courtsPage.CoAlertTrinhDuyet(), Is.False, $"Payload '{p.Payload}' khong duoc thuc thi JS alert.");
            Assert.That(courtsPage.CoThongBaoKhongCoSan(), Is.True);
        }

        SetActualResult($"Cả {payloads.Count} chuỗi SQLi/XSS trả HTTP 200, không chạy script, hiện empty-state an toàn.");
    }

    [Test]
    [Description("Bien nghi van asp-route-area: loc area=Admin kiem tra link chip mon van giu o /Courts")]
    [TestMeta("SEARCH_10", "Tìm sân", "UC01 - Biên nghi vấn asp-route-area=Admin", "Boundary", "P2",
        "Web hoạt động",
        "1. Mở /Courts?area=Admin\n2. Kiểm tra href của các chip môn .sb-sport-chip",
        "area=Admin (trùng tên MVC Area Admin)",
        "Link chip môn phải trỏ về /Courts?...&area=Admin, không bị định tuyến nhầm sang /Admin/Courts",
        "Chức năng Tìm sân — Biên route area")]
    public void SEARCH_10_LocKhuVucTrungTenAreaAdmin_ChipMonKhongChuyenSaiRoute()
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrangVoiQuery("?area=Admin");

        var chips = courtsPage.LayDanhSachChipMon();
        Assert.That(chips, Is.Not.Empty);

        var wrongChips = chips.Where(c =>
            c.Href.Contains("/Admin/", StringComparison.OrdinalIgnoreCase)
            || !c.Href.Contains("/Courts", StringComparison.OrdinalIgnoreCase)).ToList();

        if (wrongChips.Count > 0)
        {
            var sample = $"{wrongChips[0].Text} -> {wrongChips[0].Href}";
            RecordBug(
                "BUG_SEARCH_10",
                "asp-route-area bị xung đột với MVC Area khi lọc khu vực 'Admin'",
                "Medium", "P2",
                "1. Mở /Courts?area=Admin\n2. Kiểm tra href các chip môn .sb-sport-chip",
                "href trỏ về /Courts?sportId=...&area=Admin",
                $"href bị sinh sai thành {sample}");
            SetActualResult($"LỖI WEB: chip môn sinh link sai ({sample}).");
        }

        Assert.That(wrongChips, Is.Empty,
            $"Chip mon bi sinh sai route khi area=Admin: {string.Join("; ", wrongChips.Select(x => x.Href))}");
        SetActualResult($"Tất cả {chips.Count} chip môn giữ đúng route /Courts khi area=Admin.");
    }
}

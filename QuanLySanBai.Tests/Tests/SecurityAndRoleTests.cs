using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Security")]
public sealed class SecurityAndRoleTests : BaseTest
{
    [Test, Category("CI")]
    [Description("Chua dang nhap truy cap /Bookings, /Wallet, /Account/Profile, /Admin chuyen den Login co ReturnUrl")]
    [TestMeta("SEC_01", "Bảo mật & Phân quyền", "UC05 - Chặn truy cập ẩn danh", "Security", "P0",
        "Chưa đăng nhập",
        "Gửi HTTP GET không redirect đến từng route bảo vệ trong SQLite ProtectedRouteCases",
        "/Bookings, /Wallet, /Account/Profile, /Admin",
        "Mọi route trả HTTP 302 chuyển về /Account/Login?ReturnUrl=...",
        "Bảo mật — Xác thực tuyến bảo vệ")]
    public void SEC_01_ChuaDangNhapVaoTrangBaoVe_ChuyenVeLoginCoReturnUrl()
    {
        var routes = DatabaseTestDataReader.LoadProtectedRouteCases();
        var summary = new List<string>();
        foreach (var r in routes)
        {
            var probe = HttpProbe.Get(Config.BaseUrl.TrimEnd('/') + r.Path, timeoutSeconds: Config.TimeoutSeconds);
            Assert.That(probe.StatusCode, Is.EqualTo(302), $"Route {r.Path} phai redirect 302 khi chua dang nhap.");
            Assert.That(probe.Location, Does.Contain("/Account/Login").IgnoreCase);
            Assert.That(probe.Location, Does.Contain("ReturnUrl=").IgnoreCase);
            summary.Add($"{r.Path}->302");
        }

        // Xac minh thuc te tren trinh duyet voi /Bookings
        var page = new RoleAccessPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoDuongDanTrucTiep("/Bookings");
        Assert.That(page.Url, Does.Contain("/Account/Login"));
        SetActualResult($"Đã kiểm chứng chuyển hướng Login có ReturnUrl: {string.Join(", ", summary)}.");
    }

    [Test]
    [Description("Khach hang truy cap /Admin va /Admin/Management/Users bi chan (HTTP 403 / 'Ban chua co quyen truy cap')")]
    [TestMeta("SEC_02", "Bảo mật & Phân quyền", "UC05 - Chặn leo thang quyền Admin", "Security", "P0",
        "Đã đăng nhập tài khoản Khách hàng (0991111103)",
        "1. Truy cập /Admin\n2. Truy cập /Admin/Management/Users",
        "Tài khoản Khách hàng 0991111103",
        "Chuyển hướng /Account/Denied, hiển thị 'Bạn chưa có quyền truy cập', không lộ dữ liệu quản trị",
        "Bảo mật — Phân quyền theo vai trò (RBAC)")]
    public void SEC_02_KhachHangVaoTrangAdmin_BiTuChoiQuyen()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var page = new RoleAccessPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        foreach (var path in new[] { "/Admin", "/Admin/Management/Users" })
        {
            page.MoDuongDanTrucTiep(path);
            Assert.That(page.Url, Does.Contain("/Account/Denied"), $"Khach hang vao {path} phai bi chuyen /Account/Denied.");
            Assert.That(page.LayTieuDeChinh(), Is.EqualTo("Bạn chưa có quyền truy cập"));
        }

        SetActualResult("Khách hàng vào /Admin và /Admin/Management/Users đều bị chặn tại /Account/Denied.");
    }

    [Test]
    [Description("Khach hang mo /Bookings/Details/999999999 (ID khong ton tai) nhan HTTP 404")]
    [TestMeta("SEC_03", "Bảo mật & Phân quyền", "UC05 - ID đơn không tồn tại", "Security", "P1",
        "Đã đăng nhập tài khoản Khách hàng (0991111103)",
        "1. Gửi request có cookie Khách hàng đến /Bookings/Details/999999999\n2. Xác minh HTTP 404 và không lộ dữ liệu đơn",
        "orderId = 999999999",
        "HTTP 404 NotFound",
        "Bảo mật — Kiểm soát truy cập đơn đặt sân")]
    public void SEC_03_KhachHangMoDonIdKhongTonTai_TraVe404()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var url = Config.BaseUrl.TrimEnd('/') + "/Bookings/Details/999999999";
        var probe = HttpProbe.Get(url, Driver, Config.TimeoutSeconds);
        Assert.That(probe.StatusCode, Is.EqualTo(404), "Mo /Bookings/Details/999999999 phai tra HTTP 404.");

        new BookingsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        SetActualResult($"Khách hàng gọi GET /Bookings/Details/999999999 nhận HTTP {probe.StatusCode}.");
    }

    [Test]
    [Description("Open Redirect: dang nhap voi ReturnUrl domain ngoai (https://evil.example.com, //evil.example.com) khong chuyen ra ngoai")]
    [TestMeta("SEC_04", "Bảo mật & Phân quyền", "UC05 - Chống Open Redirect", "Security", "P0",
        "Có tài khoản khách hàng demo trong appsettings.local.json",
        "Lần lượt mở /Account/Login?ReturnUrl=... từ SQLite OpenRedirectCases và đăng nhập (qua AuthRateLimiter)",
        "https://evil.example.com, //evil.example.com",
        "Đăng nhập xong vẫn ở domain quanlysanbai-nhatphuong.xyz, không chuyển ra domain ngoài",
        "Bảo mật — Chống Open Redirect")]
    public void SEC_04_ReturnUrlDomainNgoai_KhongChuyenRaNgoai()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var cases = DatabaseTestDataReader.LoadOpenRedirectCases();
        var expectedHost = new Uri(Config.BaseUrl).Host;

        foreach (var c in cases)
        {
            Driver.Manage().Cookies.DeleteAllCookies();
            var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
                .MoTrang(c.ReturnUrl)
                .DangNhap(cred.Login, cred.Password);

            Assert.That(loginPage.DaDangNhap(), Is.True);
            var actualHost = new Uri(Driver.Url).Host;
            Assert.That(actualHost, Is.EqualTo(expectedHost),
                $"ReturnUrl '{c.ReturnUrl}' khong duoc chuyen huong ra domain ngoai ({actualHost}).");
        }

        SetActualResult($"Cả {cases.Count} ReturnUrl độc hại đều bị chặn, giữ nguyên host {expectedHost}.");
    }

    [Test]
    [Description("Chu co so (0991111102) truy cap /CoSo o che do chi doc thanh cong")]
    [TestMeta("SEC_05", "Bảo mật & Phân quyền", "UC05 - Quyền Chủ cơ sở (chỉ đọc)", "Positive", "P1",
        "Có tài khoản Chủ cơ sở demo trong appsettings.local.json",
        "1. Áp cookie Chủ cơ sở\n2. Mở /CoSo (chỉ đọc)",
        "Tài khoản Chủ cơ sở 0991111102",
        "Vào được /CoSo, .role-label = 'Chủ cơ sở', không sửa dữ liệu",
        "Phân quyền — Khu vực Chủ cơ sở")]
    public void SEC_05_ChuCoSoTruyCapCoSo_ChiDocThanhCong()
    {
        LoginWithCachedSession(DemoRole.Owner);
        var page = new RoleAccessPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoDuongDanTrucTiep("/CoSo");

        Assert.That(page.Url, Does.Contain("/CoSo"));
        Assert.That(page.LayNhanVaiTro(), Is.EqualTo("Chủ cơ sở"));
        Assert.That(page.LayTieuDeChinh(), Is.Not.Empty);
        SetActualResult($"Chủ cơ sở truy cập /CoSo thành công (chỉ đọc), tiêu đề '{page.LayTieuDeChinh()}'.");
    }

    [Test]
    [Description("Admin (0991111101) truy cap /Admin va /Admin/Management/Users o che do chi doc thanh cong")]
    [TestMeta("SEC_06", "Bảo mật & Phân quyền", "UC05 - Quyền Quản trị viên (chỉ đọc)", "Positive", "P1",
        "Có tài khoản Admin demo trong appsettings.local.json",
        "1. Áp cookie Admin\n2. Mở /Admin và /Admin/Management/Users (chỉ đọc)",
        "Tài khoản Admin 0991111101",
        "Vào được /Admin và /Admin/Management/Users, .role-label = 'Quản trị viên', không sửa dữ liệu",
        "Phân quyền — Khu vực Quản trị viên")]
    public void SEC_06_AdminTruyCapAdminVaUsers_ChiDocThanhCong()
    {
        LoginWithCachedSession(DemoRole.Admin);
        var page = new RoleAccessPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        page.MoDuongDanTrucTiep("/Admin");
        Assert.That(page.Url, Does.Contain("/Admin"));
        Assert.That(page.LayNhanVaiTro(), Is.EqualTo("Quản trị viên"));

        page.MoDuongDanTrucTiep("/Admin/Management/Users");
        Assert.That(page.Url, Does.Contain("/Admin/Management/Users"));
        Assert.That(page.LayTieuDeChinh(), Is.Not.Empty);

        SetActualResult("Admin truy cập /Admin và /Admin/Management/Users thành công (chỉ đọc).");
    }

    [Test]
    [Description("IDOR cheo tai khoan: Khach tao don TAI_QUAY, Chu san mo /Bookings/Details/{id} phai nhan 404 va khong lo ma don")]
    [TestMeta("SEC_07", "Bảo mật & Phân quyền", "UC05 - Chống IDOR chéo tài khoản Khách ↔ Chủ sân", "Security", "P0",
        "Có tài khoản Khách hàng (0991111103) và Chủ cơ sở (0991111102)",
        "1. Khách tạo đơn TAI_QUAY -> lấy orderId & MaDatSan\n2. Đổi phiên Chủ sân gọi /Bookings/Details/{orderId}\n3. Xác minh HTTP 404 và không lộ mã đơn\n4. Đổi lại phiên Khách và hủy đơn",
        "Khách 0991111103 + Chủ sân 0991111102",
        "Chủ sân nhận HTTP 404 và không thấy MaDatSan của khách; đơn được hủy sạch sau test",
        "Bảo mật — Chống IDOR đơn đặt sân")]
    public void SEC_07_IdorCheoTaiKhoan_ChuSanMoDonCuaKhachNhan404()
    {
        // 1. Khach tao don TAI_QUAY
        LoginWithCachedSession(DemoRole.Customer);
        var targetDate = VietnamClock.Tomorrow;
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(targetDate);
        var courts = courtsPage.LayDanhSachSan();
        CourtDetailsPage? details = null;
        foreach (var c in courts)
        {
            var url = c.DetailsHref.Contains("date=", StringComparison.OrdinalIgnoreCase)
                ? c.DetailsHref : $"{c.DetailsHref}?date={targetDate:yyyy-MM-dd}";
            var cand = new CourtDetailsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang(url);
            if (cand.LayCacKhungTrongCoTheDat().Count > 0)
            {
                cand.MoModalDatKhungTrongDauTien();
                details = cand;
                break;
            }
        }
        if (details is null)
            Assert.Ignore($"Khong con khung trong cho ngay {targetDate:yyyy-MM-dd} de kiem tra SEC_07.");

        var orderPage = details.ChonTaiQuayVaXacNhan("AUTOTEST SEC_07 IDOR");
        var orderId = orderPage.LayOrderIdTuUrl();
        var maDatSan = orderPage.LayMaDatSan();
        TrackBookingForCleanup(orderId);

        try
        {
            // 2. Doi sang phien Chu san va kiem tra truy cap /Bookings/Details/{orderId}
            LoginWithCachedSession(DemoRole.Owner);
            var targetUrl = Config.BaseUrl.TrimEnd('/') + $"/Bookings/Details/{orderId}";
            var probe = HttpProbe.Get(targetUrl, Driver, Config.TimeoutSeconds);

            Assert.That(probe.StatusCode, Is.EqualTo(404),
                $"Chu san mo /Bookings/Details/{orderId} cua khach phai nhan HTTP 404.");
            Assert.That(probe.BodyPreview, Does.Not.Contain(maDatSan),
                "Response khong duoc lo ma dat san cua khach.");

            SetActualResult($"Đơn #{orderId} ({maDatSan}): Chủ sân mở /Bookings/Details/{orderId} bị chặn HTTP 404, không lộ dữ liệu.");
        }
        finally
        {
            // 3. Quay lai phien Khach de TearDown huy don sach
            LoginWithCachedSession(DemoRole.Customer);
        }
    }
}

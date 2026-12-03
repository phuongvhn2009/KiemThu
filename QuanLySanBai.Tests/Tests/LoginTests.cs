using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Login"), NonParallelizable]
public sealed class LoginTests : BaseTest
{
    [Test, Category("Smoke")]
    [Description("Dang nhap hop le bang so dien thoai khach hang demo")]
    [TestMeta("LOGIN_01", "Đăng nhập", "UC03 - Đăng nhập bằng SĐT", "Positive", "P0",
        "Có tài khoản khách hàng demo trong appsettings.local.json",
        "1. Mở /Account/Login\n2. Nhập SĐT và mật khẩu hợp lệ\n3. Bấm Đăng nhập",
        "SĐT khách hàng demo (mật khẩu ẩn)",
        "Chuyển về /Courts, body[data-signed-in='true'], nhãn vai trò 'Khách hàng'",
        "Chức năng Đăng nhập bằng SĐT")]
    public void LOGIN_01_DangNhapBangSdt_ThanhCong()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        loginPage.MoTrang();
        CaptureStep("01_login_form");

        loginPage.DangNhap(cred.Login, cred.Password);

        Assert.That(loginPage.DaDangNhap(), Is.True, "Sau dang nhap hop le phai o trang thai da dang nhap.");
        Assert.That(loginPage.Url, Does.Contain("/Courts"));
        Assert.That(loginPage.LayNhanVaiTro(), Is.EqualTo("Khách hàng"));
        SetActualResult($"Đăng nhập thành công ({cred.Login}), chuyển về {loginPage.Url}, vai trò 'Khách hàng'.");
    }

    [Test]
    [Description("Dang nhap hop le bang email tai khoan khach hang demo")]
    [TestMeta("LOGIN_02", "Đăng nhập", "UC03 - Đăng nhập bằng Email", "Positive", "P1",
        "Có email và mật khẩu khách hàng demo trong appsettings.local.json",
        "1. Mở /Account/Login\n2. Nhập Email và mật khẩu hợp lệ\n3. Bấm Đăng nhập",
        "Email khách hàng demo (mật khẩu ẩn)",
        "Chuyển về /Courts, body[data-signed-in='true']",
        "Chức năng Đăng nhập bằng Email")]
    public void LOGIN_02_DangNhapBangEmail_ThanhCong()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .DangNhap(cred.Email, cred.Password);

        Assert.That(loginPage.DaDangNhap(), Is.True);
        Assert.That(loginPage.Url, Does.Contain("/Courts"));
        SetActualResult($"Đăng nhập thành công bằng email ({cred.Email}).");
    }

    [Test]
    [Description("Sai mat khau, tai khoan khong ton tai va chuoi SQLi tu SQLite bao loi chung")]
    [TestMeta("LOGIN_03", "Đăng nhập", "UC03 - Đăng nhập sai thông tin / SQLi", "Negative", "P1",
        "Mở /Account/Login",
        "Thử từng bộ dữ liệu trong SQLite LoginInvalidCases (qua AuthRateLimiter)",
        "SQLite LoginInvalidCases (sai MK, không tồn tại, ' OR 1=1 --)",
        "Ở lại /Account/Login, hiện 'Thông tin đăng nhập không hợp lệ hoặc tài khoản đã ngừng hoạt động.'",
        "Chức năng Đăng nhập — Ca âm & bảo mật")]
    public void LOGIN_03_DangNhapSaiThongTinVaSqli_HienThongBaoLoi()
    {
        var cases = DatabaseTestDataReader.LoadLoginInvalidCases();
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        foreach (var c in cases)
        {
            loginPage.MoTrang().DangNhap(c.LoginInput, c.PasswordInput);
            Assert.That(loginPage.DaDangNhap(), Is.False, c.GhiChu);
            Assert.That(loginPage.Url, Does.Contain("/Account/Login"));
            Assert.That(loginPage.LayThongBaoLoi(),
                Does.Contain("Thông tin đăng nhập không hợp lệ hoặc tài khoản đã ngừng hoạt động."), c.GhiChu);
        }

        SetActualResult($"Cả {cases.Count} ca đăng nhập sai/SQLi đều bị từ chối với đúng thông báo.");
    }

    [Test]
    [Description("Bo trong o dang nhap va mat khau phai hien thong bao loi bang tieng Viet (giu FAIL neu web tra tieng Anh)")]
    [TestMeta("LOGIN_04", "Đăng nhập", "UC03 - Validation bỏ trống form đăng nhập", "Negative", "P1",
        "Mở /Account/Login",
        "1. Để trống #Login và #Password\n2. Bấm Đăng nhập\n3. Kiểm tra nội dung .validation-summary-errors",
        "Login='', Password=''",
        "Ở lại /Account/Login và hiển thị thông báo lỗi hoàn toàn bằng tiếng Việt (không chứa 'field is required')",
        "Chức năng Đăng nhập — Validation tiếng Việt")]
    public void LOGIN_04_BoTrongThongTinDangNhap_HienThongBaoTiengViet()
    {
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .DangNhap("", "");

        var errorText = loginPage.LayThongBaoLoi();
        Assert.That(loginPage.Url, Does.Contain("/Account/Login"));
        Assert.That(errorText, Is.Not.Empty, "Phai hien thong bao loi khi bo trong.");

        if (errorText.Contains("field is required", StringComparison.OrdinalIgnoreCase))
        {
            RecordBug(
                "BUG_LOGIN_04",
                "Form Đăng nhập hiển thị thông báo validation tiếng Anh khi bỏ trống",
                "Medium", "P1",
                "1. Mở /Account/Login\n2. Để trống ô SĐT/Email và Mật khẩu\n3. Bấm Đăng nhập",
                "Hiển thị thông báo lỗi bằng tiếng Việt (giống form Đăng ký)",
                $"Website hiển thị tiếng Anh: '{errorText}' (do LoginModel thiếu ErrorMessage tiếng Việt)");
            SetActualResult($"LỖI WEB: hiển thị thông báo tiếng Anh '{errorText}'.");
        }

        Assert.That(errorText, Does.Not.Contain("field is required").IgnoreCase,
            $"LỖI WEB: Thông báo validation đăng nhập đang dùng tiếng Anh: '{errorText}'");
    }

    [Test, Category("Smoke")]
    [Description("Dang xuat qua POST /Account/Logout lam mat phien va chan truy cap /Bookings")]
    [TestMeta("LOGIN_05", "Đăng nhập", "UC03 - Đăng xuất phiên", "Positive", "P0",
        "Đã đăng nhập tài khoản khách hàng demo",
        "1. Đăng nhập\n2. Bấm Đăng xuất (POST /Account/Logout)\n3. Truy cập /Bookings",
        "Tài khoản khách hàng demo",
        "body[data-signed-in='false'], mở /Bookings chuyển về /Account/Login?ReturnUrl=%2FBookings",
        "Chức năng Đăng xuất")]
    public void LOGIN_05_DangXuat_MatPhienVaChanTruyCapBookings()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .DangNhap(cred.Login, cred.Password);
        Assert.That(loginPage.DaDangNhap(), Is.True);

        loginPage.DangXuat();
        Assert.That(loginPage.DaDangNhap(), Is.False, "Sau khi dang xuat body[data-signed-in] phai la false.");

        Driver.Navigate().GoToUrl(Config.BaseUrl.TrimEnd('/') + "/Bookings");
        Assert.That(Driver.Url, Does.Contain("/Account/Login"));
        Assert.That(Driver.Url, Does.Contain("ReturnUrl=%2FBookings").IgnoreCase);
        SetActualResult("Đăng xuất thành công, phiên bị hủy và /Bookings chuyển về /Account/Login.");
    }

    [Test]
    [Description("Dang nhap bang SDT co khoang trang dau/cuoi van thanh cong nho Trim")]
    [TestMeta("LOGIN_06", "Đăng nhập", "UC03 - Biên khoảng trắng đầu/cuối SĐT", "Boundary", "P2",
        "Có tài khoản khách hàng demo trong appsettings.local.json",
        "1. Mở /Account/Login\n2. Nhập ' 0991111103 ' và mật khẩu đúng\n3. Bấm Đăng nhập",
        "Login=' 0991111103 '",
        "Đăng nhập thành công (data-signed-in='true')",
        "Chức năng Đăng nhập — Xử lý khoảng trắng")]
    public void LOGIN_06_DangNhapSdtCoKhoangTrangDauCuoi_ThanhCong()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        var loginPage = new LoginPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .DangNhap($"  {cred.Login}  ", cred.Password);

        Assert.That(loginPage.DaDangNhap(), Is.True, "Server phai trim khoang trang dau/cuoi va cho dang nhap.");
        SetActualResult($"Đăng nhập với '  {cred.Login}  ' thành công.");
    }
}

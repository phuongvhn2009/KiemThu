using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Login"), NonParallelizable]
public sealed class LoginTests : BaseTest
{
    [Test, Category("Smoke")]
    [Description("Dang nhap hop le bang so dien thoai khach hang demo")]
    [TestMeta(
        maTc: "LOGIN_01",
        module: "Đăng nhập",
        useCase: "UC03 - Đăng nhập tài khoản",
        testType: "Positive",
        priority: "P0",
        precondition: "Có tài khoản khách hàng demo trong appsettings.local.json",
        steps: "1. Mở /Account/Login\n2. Nhập SĐT và mật khẩu hợp lệ\n3. Bấm Đăng nhập",
        testData: "SĐT khách hàng demo (mật khẩu ẩn)",
        expectedResult: "Chuyển về /Courts, body[data-signed-in='true'], nhãn vai trò 'Khách hàng'",
        requirement: "Chức năng Đăng nhập bằng SĐT")]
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
}

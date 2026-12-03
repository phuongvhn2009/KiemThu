using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Data;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Login")]
public class LoginTests : BaseTest
{
    public static IEnumerable<TestCaseData> DanhSachTaiKhoan() =>
        DatabaseTestDataReader.LoadLoginCases().Select((u, i) =>
        {
            var nhan = string.IsNullOrEmpty(u.Username) ? "empty" : u.Username;
            var tc = new TestCaseData(u.Username, u.Password, u.ThanhCong, u.GhiChu)
                .SetName($"DangNhap_{i:00}_{nhan}")
                .SetDescription(u.GhiChu);

            if (u.Username == "standard_user" && u.ThanhCong)
                tc.SetCategory("Smoke");
            if (u.Username == "performance_glitch_user")
                tc.SetCategory("Slow");

            return tc;
        });

    [Test, Category("Smoke"), Description("Mo trang chu SauceDemo va kiem tra tieu de Swag Labs")]
    public void MoTrangChu_HienThiTieuDeSwagLabs()
    {
        TestContext.Out.WriteLine(LoginPage.TieuDeTrang);
        Assert.That(LoginPage.TieuDeTrang, Is.EqualTo("Swag Labs"));
        Assert.That(LoginPage.Url, Does.StartWith(Config.BaseUrl.TrimEnd('/')));
    }

    [TestCaseSource(nameof(DanhSachTaiKhoan))]
    public void DangNhap_TheoDuLieuDatabase(string username, string password, bool thanhCong, string ghiChu)
    {
        var inventoryPage = LoginPage.DangNhap(username, password);
        Assert.That(inventoryPage.DaHienThi(), Is.EqualTo(thanhCong), ghiChu);

        if (thanhCong)
        {
            Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));
            Assert.That(inventoryPage.LayTieuDe(), Is.EqualTo("Products"));
        }
        else
        {
            Assert.That(LoginPage.LayThongBaoLoi(), Does.StartWith("Epic sadface:"));
        }
    }
}

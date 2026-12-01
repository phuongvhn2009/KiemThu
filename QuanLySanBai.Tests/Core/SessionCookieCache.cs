using System.Collections.Concurrent;
using OpenQA.Selenium;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Core;

public enum DemoRole
{
    Customer,
    Owner,
    Admin
}

public static class SessionCookieCache
{
    private static readonly ConcurrentDictionary<DemoRole, IReadOnlyList<Cookie>> Cache = new();
    private static readonly ConcurrentDictionary<DemoRole, object> RoleLocks = new();

    public static void Reset() => Cache.Clear();

    public static AccountCredential RequireCredential(TestConfig config, DemoRole role)
    {
        var cred = role switch
        {
            DemoRole.Customer => config.Accounts.Customer,
            DemoRole.Owner => config.Accounts.Owner,
            DemoRole.Admin => config.Accounts.Admin,
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };

        if (!cred.HasCredentials)
            throw new BlockedTestException(
                $"BLOCKED: Thieu mat khau cho vai tro {role} (can tao Config/appsettings.local.json hoac bien moi truong).");

        return cred;
    }

    public static void ApplySession(IWebDriver driver, TestConfig config, DemoRole role)
    {
        var cookies = GetOrCreateCookies(config, role);
        driver.Navigate().GoToUrl(config.BaseUrl);
        driver.Manage().Cookies.DeleteAllCookies();
        foreach (var cookie in cookies)
        {
            try
            {
                driver.Manage().Cookies.AddCookie(cookie);
            }
            catch (Exception ex)
            {
                Log.Warn($"Bo qua cookie '{cookie.Name}': {ex.Message}");
            }
        }
    }

    private static IReadOnlyList<Cookie> GetOrCreateCookies(TestConfig config, DemoRole role)
    {
        if (Cache.TryGetValue(role, out var existing)) return existing;

        var gate = RoleLocks.GetOrAdd(role, _ => new object());
        lock (gate)
        {
            if (Cache.TryGetValue(role, out existing)) return existing;

            var cred = RequireCredential(config, role);
            using var tempDriver = DriverFactory.Create(config);
            try
            {
                var loginPage = new LoginPage(tempDriver, config.BaseUrl, config.TimeoutSeconds);
                loginPage.MoTrang();
                loginPage.DangNhap(cred.Login, cred.Password);
                if (!loginPage.DaDangNhap())
                    throw new BlockedTestException($"BLOCKED: Dang nhap that bai cho tai khoan {role} ({cred.Login}).");

                var cookies = tempDriver.Manage().Cookies.AllCookies.ToList();
                Cache[role] = cookies;
                Log.Info($"SessionCookieCache: da luu {cookies.Count} cookie cho vai tro {role} ({cred.Login})");
                return cookies;
            }
            finally
            {
                try { tempDriver.Quit(); } catch { }
            }
        }
    }
}

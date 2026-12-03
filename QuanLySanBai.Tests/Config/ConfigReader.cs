using Microsoft.Extensions.Configuration;

namespace QuanLySanBai.Tests.Config;

public static class ConfigReader
{
    private static readonly string[] SupportedBrowsers = ["chrome", "firefox", "edge"];
    private static readonly object Sync = new();
    private static TestConfig? _cached;

    public static TestConfig Load()
    {
        if (_cached is not null) return _cached;
        lock (Sync)
        {
            if (_cached is not null) return _cached;

            var baseDir = AppContext.BaseDirectory;
            var configDir = Path.Combine(baseDir, "Config");
            var configPath = Path.Combine(configDir, "appsettings.json");
            if (!File.Exists(configPath))
                throw new FileNotFoundException($"Khong tim thay file cau hinh: {configPath}");

            var builder = new ConfigurationBuilder()
                .SetBasePath(configDir)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables();

            var root = builder.Build();
            var cfg = root.Get<TestConfig>()
                ?? throw new InvalidOperationException("Khong doc duoc cau hinh tu Config/appsettings.json.");

            OverrideFromEnv(cfg);
            Validate(cfg);
            _cached = cfg;
            return cfg;
        }
    }

    private static void OverrideFromEnv(TestConfig cfg)
    {
        if (Env("TEST_BASE_URL") is { } baseUrl) cfg.BaseUrl = baseUrl;
        if (Env("TEST_BROWSER") is { } browser) cfg.Browser = browser;
        if (Env("TEST_DB_PATH") is { } dbPath) cfg.DatabasePath = dbPath;
        if (bool.TryParse(Env("TEST_HEADLESS"), out var headless)) cfg.Headless = headless;
        if (int.TryParse(Env("TEST_TIMEOUT_SECONDS"), out var timeout) && timeout > 0) cfg.TimeoutSeconds = timeout;

        if (Env("QLSB_CUSTOMER_PASSWORD") is { } custPw) cfg.Accounts.Customer.Password = custPw;
        if (Env("QLSB_OWNER_PASSWORD") is { } ownerPw) cfg.Accounts.Owner.Password = ownerPw;
        if (Env("QLSB_ADMIN_PASSWORD") is { } adminPw) cfg.Accounts.Admin.Password = adminPw;
    }

    private static string? Env(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void Validate(TestConfig cfg)
    {
        if (!Uri.TryCreate(cfg.BaseUrl, UriKind.Absolute, out _))
            throw new InvalidOperationException($"BaseUrl khong hop le: '{cfg.BaseUrl}'.");

        if (!SupportedBrowsers.Contains(cfg.Browser.Trim().ToLowerInvariant()))
            throw new InvalidOperationException(
                $"Browser khong duoc ho tro: '{cfg.Browser}'. Chi ho tro: Chrome, Firefox, Edge.");

        if (cfg.TimeoutSeconds <= 0)
            throw new InvalidOperationException("TimeoutSeconds phai > 0.");

        cfg.BaseUrl = cfg.BaseUrl.TrimEnd('/') + "/";
    }
}

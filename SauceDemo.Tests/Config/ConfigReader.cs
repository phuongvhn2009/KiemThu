using Microsoft.Extensions.Configuration;

namespace SauceDemo.Tests.Config;

public static class ConfigReader
{
    public static TestConfig Load()
    {
        var root = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("Config/appsettings.json", optional: false)
            .Build();

        using var lifetime = root as IDisposable;
        var config = root.Get<TestConfig>()
            ?? throw new InvalidDataException("Khong doc duoc cau hinh tu Config/appsettings.json.");

        var envBrowser = Environment.GetEnvironmentVariable("TEST_BROWSER");
        if (!string.IsNullOrWhiteSpace(envBrowser))
            config.Browser = envBrowser;

        var envDbPath = Environment.GetEnvironmentVariable("TEST_DB_PATH");
        if (!string.IsNullOrWhiteSpace(envDbPath))
            config.DatabasePath = envDbPath;

        foreach (var url in new[] { config.BaseUrl, config.LabBaseUrl })
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
                throw new InvalidDataException($"URL cau hinh khong hop le: '{url}'.");
        }

        if (string.IsNullOrWhiteSpace(config.Browser) ||
            string.IsNullOrWhiteSpace(config.DatabasePath) ||
            config.TimeoutSeconds <= 0 ||
            config.WindowWidth <= 0 ||
            config.WindowHeight <= 0)
        {
            throw new InvalidDataException("Browser, DatabasePath, TimeoutSeconds, WindowWidth va WindowHeight phai hop le.");
        }

        return config;
    }
}

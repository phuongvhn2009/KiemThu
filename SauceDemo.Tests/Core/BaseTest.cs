using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SauceDemo.Tests.Config;
using SauceDemo.Tests.Pages;
using SauceDemo.Tests.Utilities;

namespace SauceDemo.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestConfig Config = null!;
    protected LoginPage LoginPage = null!;
    private Stopwatch stopwatch = null!;

    [SetUp]
    public void SetUp()
    {
        stopwatch = Stopwatch.StartNew();
        Config = ConfigReader.Load();
        Log.Info($"START {TestContext.CurrentContext.Test.Name} | Browser={Config.Browser} | BaseUrl={Config.BaseUrl}");

        Driver = DriverFactory.Create(Config);
        LoginPage = new LoginPage(Driver, Config.TimeoutSeconds);
        try
        {
            LoginPage.MoTrang(Config.BaseUrl);
        }
        catch
        {
            try { Driver.Quit(); } finally { Driver.Dispose(); Driver = null!; }
            throw;
        }
    }

    [TearDown]
    public void TearDown()
    {
        stopwatch?.Stop();
        var durationMs = stopwatch?.ElapsedMilliseconds ?? 0;
        var test = TestContext.CurrentContext.Test;
        var currentUrl = Config?.BaseUrl ?? "";

        try
        {
            if (Driver is not null && !string.IsNullOrWhiteSpace(Driver.Url))
                currentUrl = Driver.Url;
        }
        catch { }

        try
        {
            var result = TestContext.CurrentContext.Result;
            var outcome = result.Outcome.Status;
            var status = outcome switch
            {
                TestStatus.Passed => "PASS",
                TestStatus.Failed => "FAIL",
                TestStatus.Skipped => "SKIP",
                _ => outcome.ToString().ToUpperInvariant()
            };
            var compactError = CompactSingleLine(result.Message);
            var screenshotPath = "";

            if (outcome == TestStatus.Failed)
            {
                try
                {
                    var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                    screenshotPath = ScreenshotHelper.Capture(Driver, dir) ?? "";
                }
                catch (Exception ex)
                {
                    Log.Error($"Khong chup duoc anh loi cho {test.Name}: {ex.Message}");
                }

                Log.Error($"FAIL {test.Name} ({durationMs}ms) | URL={currentUrl} | Error={compactError} | Screenshot={screenshotPath}");
            }
            else
            {
                Log.Info($"{status} {test.Name} ({durationMs}ms) | URL={currentUrl}");
            }

            var categories = string.Join(", ",
                GetType().GetCustomAttributes(typeof(CategoryAttribute), inherit: true)
                    .OfType<CategoryAttribute>()
                    .Select(c => c.Name)
                    .Concat(test.Properties["Category"].OfType<string>())
                    .Distinct(StringComparer.OrdinalIgnoreCase));
            var scenario = test.Properties["Description"].OfType<string>().FirstOrDefault() ?? "";

            TestReportCollector.Record(new TestRunRecord(
                TestName: test.Name,
                FixtureName: GetType().Name,
                Categories: categories,
                Scenario: scenario,
                Url: currentUrl,
                Status: status,
                DurationMs: durationMs,
                ErrorMessage: compactError,
                ScreenshotPath: screenshotPath,
                FinishedAt: DateTime.UtcNow));
        }
        finally
        {
            try { Driver?.Quit(); } finally { Driver?.Dispose(); }
        }
    }

    private static string CompactSingleLine(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? ""
            : string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}

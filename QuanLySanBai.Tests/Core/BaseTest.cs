using System.Diagnostics;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Reporting;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestConfig Config = null!;
    private Stopwatch _stopwatch = null!;
    private List<string> _stepScreenshots = [];
    private List<long> _trackedBookingIds = [];
    private string _actualSummary = "";
    private bool _isBlocked;
    private string _blockedReason = "";

    protected string CurrentMaTc =>
        TestContext.CurrentContext.Test.Properties.Get(TestMetaAttribute.KeyMaTc)?.ToString()
        ?? TestContext.CurrentContext.Test.Name;

    [SetUp]
    public void SetUp()
    {
        _stopwatch = Stopwatch.StartNew();
        _stepScreenshots = [];
        _trackedBookingIds = [];
        _actualSummary = "";
        _isBlocked = false;
        _blockedReason = "";

        Config = ConfigReader.Load();
        if (string.IsNullOrWhiteSpace(TestReportCollector.RunDirectory))
        {
            var fallbackRoot = Path.Combine(TestContext.CurrentContext.WorkDirectory, "reports");
            TestReportCollector.InitializeRun(fallbackRoot);
            Log.Configure(Path.Combine(TestReportCollector.RunDirectory, "test.log"));
        }

        Log.Info($"START {CurrentMaTc} ({TestContext.CurrentContext.Test.Name}) | Browser={Config.Browser} | BaseUrl={Config.BaseUrl}");

        if (!SiteHealthCheck.EnsureHealthy(Config))
        {
            _isBlocked = true;
            _blockedReason = SiteHealthCheck.FailureReason;
            Assert.Fail(_blockedReason);
        }

        Driver = DriverFactory.Create(Config);
    }

    protected void CaptureStep(string stepName)
    {
        var path = ScreenshotHelper.Capture(Driver, TestReportCollector.ScreenshotDirectory, CurrentMaTc, stepName, "STEP");
        if (!string.IsNullOrWhiteSpace(path)) _stepScreenshots.Add(path);
    }

    protected void SetActualResult(string summary) => _actualSummary = summary;

    protected void RecordBug(
        string bugId,
        string title,
        string severity,
        string priority,
        string stepsToReproduce,
        string expected,
        string actual)
    {
        var shot = ScreenshotHelper.Capture(Driver, TestReportCollector.ScreenshotDirectory, CurrentMaTc, bugId, "FAIL") ?? "";
        if (!string.IsNullOrWhiteSpace(shot)) _stepScreenshots.Add(shot);

        TestReportCollector.RecordBug(new BugRecord(
            BugId: bugId,
            MaTc: CurrentMaTc,
            Title: title,
            Severity: severity,
            Priority: priority,
            StepsToReproduce: stepsToReproduce,
            Expected: expected,
            Actual: actual,
            Environment: $"{Config.Browser} | {Config.BaseUrl}",
            ScreenshotPath: shot,
            Status: "Open"));
    }

    protected void TrackBookingForCleanup(long bookingId)
    {
        if (bookingId > 0 && !_trackedBookingIds.Contains(bookingId))
            _trackedBookingIds.Add(bookingId);
    }

    protected void MarkBookingCleaned(long bookingId) => _trackedBookingIds.Remove(bookingId);

    protected void LoginWithCachedSession(DemoRole role)
    {
        try
        {
            SessionCookieCache.ApplySession(Driver, Config, role);
        }
        catch (BlockedTestException ex)
        {
            _isBlocked = true;
            _blockedReason = ex.Message;
            Assert.Fail(ex.Message);
        }
    }

    protected AccountCredential RequireCredentialOrBlock(DemoRole role)
    {
        try
        {
            return SessionCookieCache.RequireCredential(Config, role);
        }
        catch (BlockedTestException ex)
        {
            _isBlocked = true;
            _blockedReason = ex.Message;
            Assert.Fail(ex.Message);
            throw;
        }
    }

    [TearDown]
    public void TearDown()
    {
        _stopwatch?.Stop();
        var durationMs = _stopwatch?.ElapsedMilliseconds ?? 0;
        var test = TestContext.CurrentContext.Test;
        var result = TestContext.CurrentContext.Result;
        var currentUrl = Config?.BaseUrl ?? "";

        try
        {
            if (Driver is not null && !string.IsNullOrWhiteSpace(Driver.Url))
                currentUrl = Driver.Url;
        }
        catch { }

        var outcome = result.Outcome.Status;
        var status = _isBlocked || (result.Message?.Contains("BLOCKED:", StringComparison.OrdinalIgnoreCase) ?? false)
            ? "BLOCKED"
            : outcome switch
            {
                TestStatus.Passed => "PASS",
                TestStatus.Failed => "FAIL",
                TestStatus.Skipped => "SKIP",
                _ => outcome.ToString().ToUpperInvariant()
            };

        var compactError = CompactSingleLine(_isBlocked ? _blockedReason : result.Message);
        var pageSourcePath = "";

        try
        {
            if (Driver is not null)
            {
                var finalShot = ScreenshotHelper.Capture(Driver, TestReportCollector.ScreenshotDirectory, CurrentMaTc, "final", status);
                if (!string.IsNullOrWhiteSpace(finalShot)) _stepScreenshots.Add(finalShot);

                if (status is "FAIL" or "BLOCKED")
                    pageSourcePath = ScreenshotHelper.SavePageSource(Driver, TestReportCollector.EvidenceDirectory, CurrentMaTc) ?? "";
            }

            CleanupTrackedBookings();
        }
        catch (Exception ex)
        {
            Log.Error($"Loi trong TearDown cho {CurrentMaTc}: {ex.Message}");
        }
        finally
        {
            try { Driver?.Quit(); } finally { Driver?.Dispose(); Driver = null!; }
        }

        if (status is "FAIL" or "BLOCKED")
            Log.Error($"{status} {CurrentMaTc} ({durationMs}ms) | URL={currentUrl} | Error={compactError}");
        else
            Log.Info($"{status} {CurrentMaTc} ({durationMs}ms) | URL={currentUrl}");

        string Prop(string key, string fallback = "") =>
            test.Properties.Get(key)?.ToString() ?? fallback;

        var scenario = test.Properties["Description"].OfType<string>().FirstOrDefault() ?? test.Name;
        var actual = !string.IsNullOrWhiteSpace(_actualSummary)
            ? _actualSummary
            : status == "PASS" ? "Đạt kỳ vọng" : compactError;

        TestReportCollector.Record(new TestRunRecord(
            MaTc: CurrentMaTc,
            TestName: test.Name,
            FixtureName: GetType().Name,
            Module: Prop(TestMetaAttribute.KeyModule, GetType().Name),
            UseCase: Prop(TestMetaAttribute.KeyUseCase, GetType().Name),
            Scenario: scenario,
            TestType: Prop(TestMetaAttribute.KeyTestType, "Positive"),
            Priority: Prop(TestMetaAttribute.KeyPriority, "P1"),
            Precondition: Prop(TestMetaAttribute.KeyPrecondition),
            Steps: Prop(TestMetaAttribute.KeySteps),
            TestData: Prop(TestMetaAttribute.KeyTestData),
            ExpectedResult: Prop(TestMetaAttribute.KeyExpected),
            ActualResult: actual,
            Status: status,
            Url: currentUrl,
            DurationMs: durationMs,
            ErrorMessage: compactError,
            StackTrace: CompactSingleLine(result.StackTrace),
            ScreenshotPaths: _stepScreenshots.ToList(),
            PageSourcePath: pageSourcePath,
            Requirement: Prop(TestMetaAttribute.KeyRequirement),
            FinishedAt: DateTime.UtcNow));
    }

    private void CleanupTrackedBookings()
    {
        if (_trackedBookingIds.Count == 0 || Driver is null) return;
        foreach (var orderId in _trackedBookingIds.ToList())
        {
            try
            {
                Log.Info($"TearDown cleanup: huy don TAI_QUAY #{orderId}");
                var details = new BookingDetailsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
                details.MoDon(orderId);
                if (details.CoTheHuyChuaThuTien())
                {
                    details.HuyDonChuaThuTien("AUTOTEST cleanup tu dong trong TearDown");
                    Log.Info($"TearDown cleanup OK: da huy don #{orderId}");
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"TearDown cleanup khong huy duoc don #{orderId}: {ex.Message}");
            }
        }
    }

    private static string CompactSingleLine(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? ""
            : string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}

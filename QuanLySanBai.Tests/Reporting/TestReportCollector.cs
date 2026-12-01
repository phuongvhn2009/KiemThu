using System.Collections.Concurrent;

namespace QuanLySanBai.Tests.Reporting;

public sealed record TestRunRecord(
    string MaTc,
    string TestName,
    string FixtureName,
    string Module,
    string UseCase,
    string Scenario,
    string TestType,
    string Priority,
    string Precondition,
    string Steps,
    string TestData,
    string ExpectedResult,
    string ActualResult,
    string Status,
    string Url,
    long DurationMs,
    string ErrorMessage,
    string StackTrace,
    IReadOnlyList<string> ScreenshotPaths,
    string PageSourcePath,
    string Requirement,
    DateTime FinishedAt);

public sealed record BugRecord(
    string BugId,
    string MaTc,
    string Title,
    string Severity,
    string Priority,
    string StepsToReproduce,
    string Expected,
    string Actual,
    string Environment,
    string ScreenshotPath,
    string Status);

public sealed record ExportedReports(
    string RunFolder,
    string ExcelPath,
    string HtmlPath,
    string PdfPath,
    string ZipPath);

public static class TestReportCollector
{
    private static readonly object Sync = new();
    private static ConcurrentBag<TestRunRecord> _records = [];
    private static ConcurrentBag<BugRecord> _bugs = [];
    private static ConcurrentBag<string> _createdAccounts = [];

    public static string RunStamp { get; private set; } = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    public static string RunDirectory { get; private set; } = "";
    public static string ScreenshotDirectory => Path.Combine(RunDirectory, "screenshots");
    public static string EvidenceDirectory => Path.Combine(RunDirectory, "evidence");

    public static int Count => _records.Count;

    public static void InitializeRun(string reportsRoot)
    {
        lock (Sync)
        {
            _records = [];
            _bugs = [];
            _createdAccounts = [];
            RunStamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            RunDirectory = Path.Combine(reportsRoot, RunStamp);
            Directory.CreateDirectory(RunDirectory);
            Directory.CreateDirectory(ScreenshotDirectory);
            Directory.CreateDirectory(EvidenceDirectory);
        }
    }

    public static void Record(TestRunRecord record) => _records.Add(record);
    public static void RecordBug(BugRecord bug) => _bugs.Add(bug);
    public static void RecordCreatedAccount(string info) => _createdAccounts.Add(info);

    public static IReadOnlyList<TestRunRecord> GetRecords() =>
        _records.OrderBy(r => r.MaTc, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.FinishedAt)
            .ToList();

    public static IReadOnlyList<BugRecord> GetBugs() =>
        _bugs.OrderBy(b => b.BugId, StringComparer.OrdinalIgnoreCase).ToList();

    public static IReadOnlyList<string> GetCreatedAccounts() =>
        _createdAccounts.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();

    public static string ToRelativePath(string fullPath)
    {
        if (string.IsNullOrWhiteSpace(fullPath) || string.IsNullOrWhiteSpace(RunDirectory)) return "";
        try
        {
            return Path.GetRelativePath(RunDirectory, fullPath).Replace('\\', '/');
        }
        catch
        {
            return Path.GetFileName(fullPath);
        }
    }
}

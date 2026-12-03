using System.Diagnostics;
using System.IO.Compression;
using NUnit.Framework;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Reporting;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests;

[SetUpFixture]
public sealed class TestSuiteHooks
{
    [OneTimeSetUp]
    public void BeforeSuite()
    {
        SiteHealthCheck.Reset();
        SessionCookieCache.Reset();

        var reportsRoot = ResolveReportsRoot();
        TestReportCollector.InitializeRun(reportsRoot);
        Log.Configure(Path.Combine(TestReportCollector.RunDirectory, "test.log"));
        Log.Info($"SUITE START QuanLySanBai.Tests | ReportsDir={TestReportCollector.RunDirectory}");

        var cfg = ConfigReader.Load();
        SiteHealthCheck.EnsureHealthy(cfg);
    }

    [OneTimeTearDown]
    public void AfterSuite()
    {
        if (TestReportCollector.Count == 0) return;

        var cfg = ConfigReader.Load();
        var records = TestReportCollector.GetRecords();
        var bugs = TestReportCollector.GetBugs();
        var createdAccounts = TestReportCollector.GetCreatedAccounts();
        var runDir = TestReportCollector.RunDirectory;
        var stamp = TestReportCollector.RunStamp;
        var commit = ReadGitCommitShort();

        var excelPath = ExcelReportWriter.Write(runDir, stamp, records, bugs, cfg.Browser, cfg.BaseUrl, commit);
        var htmlPath = HtmlReportWriter.Write(runDir, stamp, records, bugs, createdAccounts, cfg.Browser, cfg.BaseUrl, commit);
        var pdfPath = PdfReportWriter.WriteFromHtml(htmlPath, runDir, stamp);

        var parentDir = Directory.GetParent(runDir)?.FullName ?? runDir;
        var zipPath = Path.Combine(parentDir, $"BaoCao_Lab8_{stamp}.zip");
        if (File.Exists(zipPath)) File.Delete(zipPath);
        ZipFile.CreateFromDirectory(runDir, zipPath, CompressionLevel.Optimal, includeBaseDirectory: true);

        Log.Info($"SUITE END | Total={records.Count} | Excel={excelPath} | HTML={htmlPath} | PDF={pdfPath} | Zip={zipPath}");
    }

    private static string ResolveReportsRoot()
    {
        var envRoot = Environment.GetEnvironmentVariable("TEST_REPORTS_ROOT");
        if (!string.IsNullOrWhiteSpace(envRoot)) return envRoot;

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, ".git")))
                return Path.Combine(dir.FullName, "reports");
            dir = dir.Parent;
        }
        return Path.Combine(TestContext.CurrentContext.WorkDirectory, "reports");
    }

    private static string ReadGitCommitShort()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = "rev-parse --short HEAD",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };
            using var p = Process.Start(psi);
            var output = p?.StandardOutput.ReadToEnd().Trim();
            p?.WaitForExit(3000);
            return string.IsNullOrWhiteSpace(output) ? "unknown" : output;
        }
        catch
        {
            return "unknown";
        }
    }
}

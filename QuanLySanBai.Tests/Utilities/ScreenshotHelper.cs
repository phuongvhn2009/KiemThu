using System.Text.RegularExpressions;
using NUnit.Framework;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Utilities;

public static class ScreenshotHelper
{
    private static readonly Regex UnsafeChars = new(@"[^a-zA-Z0-9_-]+", RegexOptions.Compiled);

    public static string? Capture(IWebDriver? driver, string screenshotDir, string maTc, string stepName, string status)
    {
        if (driver is not ITakesScreenshot shooter) return null;

        Directory.CreateDirectory(screenshotDir);
        var safeTc = Sanitize(string.IsNullOrWhiteSpace(maTc) ? TestContext.CurrentContext.Test.Name : maTc);
        var safeStep = Sanitize(stepName);
        var safeStatus = Sanitize(status).ToUpperInvariant();
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{safeTc}_{safeStep}_{safeStatus}_{stamp}.png";
        var fullPath = Path.Combine(screenshotDir, fileName);

        shooter.GetScreenshot().SaveAsFile(fullPath);
        TestContext.AddTestAttachment(fullPath, $"{safeTc} - {safeStep} ({safeStatus})");
        return fullPath;
    }

    public static string? SavePageSource(IWebDriver? driver, string evidenceDir, string maTc)
    {
        if (driver is null) return null;
        try
        {
            Directory.CreateDirectory(evidenceDir);
            var safeTc = Sanitize(maTc);
            var fileName = $"{safeTc}_pagesource_{DateTime.Now:yyyyMMdd_HHmmss}.html";
            var fullPath = Path.Combine(evidenceDir, fileName);
            File.WriteAllText(fullPath, driver.PageSource ?? "");
            TestContext.AddTestAttachment(fullPath, $"{safeTc} - PageSource");
            return fullPath;
        }
        catch
        {
            return null;
        }
    }

    private static string Sanitize(string value)
    {
        var cleaned = UnsafeChars.Replace(value.Trim(), "_").Trim('_');
        return string.IsNullOrEmpty(cleaned) ? "step" : cleaned;
    }
}

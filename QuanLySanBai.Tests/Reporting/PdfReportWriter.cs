using System.Diagnostics;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Reporting;

public static class PdfReportWriter
{
    public static string WriteFromHtml(string htmlPath, string runDir, string runStamp)
    {
        var pdfPath = Path.Combine(runDir, $"BaoCao_Lab8_{runStamp}.pdf");
        var browser = FindChromiumBinary();
        if (browser is null)
        {
            Log.Warn("Khong tim thay trinh duyet Chromium de in HTML -> PDF.");
            return "";
        }

        var fileUri = new Uri(Path.GetFullPath(htmlPath)).AbsoluteUri;
        var psi = new ProcessStartInfo
        {
            FileName = browser,
            Arguments = $"--headless=new --disable-gpu --no-sandbox --print-to-pdf=\"{pdfPath}\" --print-to-pdf-no-header \"{fileUri}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var proc = Process.Start(psi);
        if (proc is null) return "";
        proc.WaitForExit(30_000);
        if (proc.ExitCode == 0 && File.Exists(pdfPath))
            return pdfPath;

        Log.Warn($"In PDF that bai (exit={proc.ExitCode}).");
        return "";
    }

    private static string? FindChromiumBinary()
    {
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var seleniumCache = Path.Combine(userProfile, ".cache", "selenium", "chrome");
        if (Directory.Exists(seleniumCache))
        {
            var cached = Directory.GetFiles(seleniumCache, "chrome.exe", SearchOption.AllDirectories)
                .OrderByDescending(p => p, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
            if (!string.IsNullOrEmpty(cached)) return cached;
        }

        string[] candidates =
        [
            @"C:\Program Files\Google\Chrome\Application\chrome.exe",
            @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Google\Chrome\Application\chrome.exe"),
            @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
            "/usr/bin/google-chrome",
            "/usr/bin/chromium",
            "/usr/bin/chromium-browser"
        ];
        return candidates.FirstOrDefault(File.Exists);
    }
}

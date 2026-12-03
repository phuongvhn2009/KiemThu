using System.Net;
using System.Text;

namespace QuanLySanBai.Tests.Reporting;

public static class HtmlReportWriter
{
    public static string Write(
        string runDir,
        string runStamp,
        IReadOnlyList<TestRunRecord> records,
        IReadOnlyList<BugRecord> bugs,
        IReadOnlyList<string> createdAccounts,
        string browser,
        string baseUrl,
        string gitCommit)
    {
        var outputPath = Path.Combine(runDir, $"BaoCao_Lab8_{runStamp}.html");
        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var skipped = records.Count(r => r.Status == "SKIP");
        var blocked = records.Count(r => r.Status == "BLOCKED");
        var passRate = total == 0 ? 0.0 : (double)passed / total * 100.0;
        var modules = records.Select(r => string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(m => m)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"vi\"><head><meta charset=\"utf-8\" />");
        sb.AppendLine($"<title>Báo cáo Kiểm thử Lab 8 — {E(runStamp)}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;margin:20px;color:#111827;background:#f8fafc;}");
        sb.AppendLine("h1{margin:0 0 6px;color:#0F2233;} .meta{color:#4b5563;font-size:13px;margin-bottom:16px;}");
        sb.AppendLine(".cards{display:flex;gap:12px;flex-wrap:wrap;margin-bottom:16px;}");
        sb.AppendLine(".card{background:#fff;border:1px solid #e5e7eb;border-radius:8px;padding:12px 18px;min-width:120px;}");
        sb.AppendLine(".card .num{font-size:24px;font-weight:700;} .pass{color:#065f46;} .fail{color:#991b1b;} .blocked{color:#92400e;}");
        sb.AppendLine(".filters{display:flex;gap:10px;flex-wrap:wrap;margin-bottom:14px;align-items:center;}");
        sb.AppendLine("select,button{padding:6px 12px;border:1px solid #d1d5db;border-radius:6px;background:#fff;cursor:pointer;}");
        sb.AppendLine("table{width:100%;border-collapse:collapse;background:#fff;font-size:13px;margin-bottom:24px;}");
        sb.AppendLine("th,td{border:1px solid #e5e7eb;padding:8px;text-align:left;vertical-align:top;}");
        sb.AppendLine("th{background:#0F2233;color:#fff;}");
        sb.AppendLine(".badge{display:inline-block;padding:2px 8px;border-radius:999px;font-weight:700;font-size:11px;}");
        sb.AppendLine(".badge-PASS{background:#d1fae5;color:#065f46;} .badge-FAIL{background:#fee2e2;color:#991b1b;}");
        sb.AppendLine(".badge-BLOCKED{background:#fef3c7;color:#92400e;} .badge-SKIP{background:#e5e7eb;color:#374151;}");
        sb.AppendLine(".thumb{max-width:110px;max-height:66px;border:1px solid #cbd5e1;border-radius:4px;cursor:pointer;display:block;margin-bottom:4px;}");
        sb.AppendLine("#modal{display:none;position:fixed;inset:0;background:rgba(0,0,0,.8);align-items:center;justify-content:center;z-index:999;}");
        sb.AppendLine("#modal img{max-width:92vw;max-height:90vh;border-radius:6px;}");
        sb.AppendLine("@media print{.filters,#modal{display:none!important;} body{margin:0;background:#fff;}}");
        sb.AppendLine("</style></head><body>");

        sb.AppendLine("<h1>Báo cáo Kiểm thử Tự động — Lab 8 (QuanLySanBai)</h1>");
        sb.AppendLine($"<div class=\"meta\">Ngày chạy: <strong>{DateTime.Now:yyyy-MM-dd HH:mm:ss}</strong> · Trình duyệt: <strong>{E(browser)}</strong> · URL: <a href=\"{E(baseUrl)}\">{E(baseUrl)}</a> · Commit: <code>{E(gitCommit)}</code></div>");

        sb.AppendLine("<div class=\"cards\">");
        sb.AppendLine($"<div class=\"card\"><div>Tổng ca</div><div class=\"num\">{total}</div></div>");
        sb.AppendLine($"<div class=\"card\"><div>PASS</div><div class=\"num pass\">{passed}</div></div>");
        sb.AppendLine($"<div class=\"card\"><div>FAIL</div><div class=\"num fail\">{failed}</div></div>");
        sb.AppendLine($"<div class=\"card\"><div>SKIP</div><div class=\"num\">{skipped}</div></div>");
        sb.AppendLine($"<div class=\"card\"><div>BLOCKED</div><div class=\"num blocked\">{blocked}</div></div>");
        sb.AppendLine($"<div class=\"card\"><div>Tỉ lệ PASS</div><div class=\"num\">{passRate:0.0}%</div></div>");
        sb.AppendLine("</div>");

        sb.AppendLine("<div class=\"filters\">");
        sb.AppendLine("<label>Trạng thái: <select id=\"fStatus\" onchange=\"applyFilter()\"><option value=\"\">Tất cả</option><option value=\"PASS\">PASS</option><option value=\"FAIL\">FAIL</option><option value=\"BLOCKED\">BLOCKED</option><option value=\"SKIP\">SKIP</option></select></label>");
        sb.AppendLine("<label>Module: <select id=\"fModule\" onchange=\"applyFilter()\"><option value=\"\">Tất cả</option>");
        foreach (var m in modules) sb.AppendLine($"<option value=\"{E(m)}\">{E(m)}</option>");
        sb.AppendLine("</select></label>");
        sb.AppendLine("</div>");

        sb.AppendLine("<table id=\"tcTable\"><thead><tr><th>Mã TC</th><th>Module</th><th>Kịch bản</th><th>Loại</th><th>Trạng thái</th><th>Thời gian</th><th>URL</th><th>Kết quả thực tế / Lỗi</th><th>Ảnh minh chứng</th></tr></thead><tbody>");
        foreach (var r in records)
        {
            var mod = string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module;
            sb.AppendLine($"<tr data-status=\"{E(r.Status)}\" data-module=\"{E(mod)}\">");
            sb.AppendLine($"<td><strong>{E(r.MaTc)}</strong></td>");
            sb.AppendLine($"<td>{E(mod)}</td>");
            sb.AppendLine($"<td>{E(r.Scenario)}</td>");
            sb.AppendLine($"<td>{E(r.TestType)}</td>");
            sb.AppendLine($"<td><span class=\"badge badge-{E(r.Status)}\">{E(r.Status)}</span></td>");
            sb.AppendLine($"<td>{r.DurationMs} ms</td>");
            sb.AppendLine($"<td><a href=\"{E(r.Url)}\" target=\"_blank\">{E(r.Url)}</a></td>");
            var actual = string.IsNullOrWhiteSpace(r.ErrorMessage) ? r.ActualResult : $"{r.ActualResult} | Lỗi: {r.ErrorMessage}";
            sb.AppendLine($"<td>{E(actual)}</td>");
            sb.Append("<td>");
            foreach (var img in r.ScreenshotPaths.Where(File.Exists))
            {
                var rel = TestReportCollector.ToRelativePath(img);
                sb.Append($"<img class=\"thumb\" src=\"{E(rel)}\" alt=\"{E(r.MaTc)}\" onclick=\"openImg(this.src)\" /><a href=\"{E(rel)}\" target=\"_blank\">{E(Path.GetFileName(img))}</a><br/>");
            }
            sb.AppendLine("</td></tr>");
        }
        sb.AppendLine("</tbody></table>");

        if (bugs.Count > 0)
        {
            sb.AppendLine("<h2>Danh sách Bug phát hiện</h2><table><thead><tr><th>Mã bug</th><th>Mã TC</th><th>Tiêu đề</th><th>Mức độ</th><th>Mong đợi</th><th>Thực tế</th></tr></thead><tbody>");
            foreach (var b in bugs)
                sb.AppendLine($"<tr><td>{E(b.BugId)}</td><td>{E(b.MaTc)}</td><td>{E(b.Title)}</td><td>{E(b.Severity)}</td><td>{E(b.Expected)}</td><td>{E(b.Actual)}</td></tr>");
            sb.AppendLine("</tbody></table>");
        }

        if (createdAccounts.Count > 0)
        {
            sb.AppendLine("<h2>Tài khoản AUTOTEST đã tạo</h2><ul>");
            foreach (var acc in createdAccounts) sb.AppendLine($"<li>{E(acc)}</li>");
            sb.AppendLine("</ul>");
        }

        sb.AppendLine("<div id=\"modal\" onclick=\"this.style.display='none'\"><img id=\"modalImg\" src=\"\" /></div>");
        sb.AppendLine("<script>function openImg(s){document.getElementById('modalImg').src=s;document.getElementById('modal').style.display='flex';} function applyFilter(){const s=document.getElementById('fStatus').value;const m=document.getElementById('fModule').value;document.querySelectorAll('#tcTable tbody tr').forEach(tr=>{const ok=(!s||tr.dataset.status===s)&&(!m||tr.dataset.module===m);tr.style.display=ok?'':'none';});}</script>");
        sb.AppendLine("</body></html>");

        File.WriteAllText(outputPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return outputPath;
    }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
}

using ClosedXML.Excel;

namespace QuanLySanBai.Tests.Reporting;

public static class ExcelReportWriter
{
    public static string Write(
        string runDir,
        string runStamp,
        IReadOnlyList<TestRunRecord> records,
        IReadOnlyList<BugRecord> bugs,
        string browser,
        string baseUrl,
        string gitCommit)
    {
        var outputPath = Path.Combine(runDir, $"BaoCao_Lab8_{runStamp}.xlsx");
        using var wb = new XLWorkbook();

        BuildOverviewSheet(wb, records, browser, baseUrl, gitCommit);
        BuildTestCasesSheet(wb, "TestCases", records, includeErrorColumn: false);
        BuildTestCasesSheet(wb, "Passed", records.Where(r => r.Status == "PASS").ToList(), includeErrorColumn: false);
        BuildTestCasesSheet(wb, "Failed", records.Where(r => r.Status is "FAIL" or "BLOCKED").ToList(), includeErrorColumn: true);
        BuildBugReportSheet(wb, bugs);
        BuildTraceabilitySheet(wb, records);

        wb.SaveAs(outputPath);
        return outputPath;
    }

    private static void BuildOverviewSheet(
        XLWorkbook wb,
        IReadOnlyList<TestRunRecord> records,
        string browser,
        string baseUrl,
        string gitCommit)
    {
        var ws = wb.Worksheets.Add("TongQuan");
        ws.Cell("A1").Value = "BÁO CÁO KIỂM THỬ TỰ ĐỘNG — LAB 8 (QUANLYSANBAI)";
        ws.Range("A1:F1").Merge();
        ws.Cell("A1").Style.Font.SetBold().Font.SetFontSize(14).Font.SetFontColor(XLColor.White);
        ws.Cell("A1").Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0F2233"));

        var total = records.Count;
        var passed = records.Count(r => r.Status == "PASS");
        var failed = records.Count(r => r.Status == "FAIL");
        var skipped = records.Count(r => r.Status == "SKIP");
        var blocked = records.Count(r => r.Status == "BLOCKED");
        var passRate = total == 0 ? 0.0 : (double)passed / total;

        var meta = new (string Label, object Value)[]
        {
            ("Ngày chạy", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
            ("Người chạy", Environment.UserName),
            ("Trình duyệt", browser),
            ("URL mục tiêu", baseUrl),
            ("Git Commit", gitCommit),
            ("Tổng số ca", total),
            ("PASS", passed),
            ("FAIL", failed),
            ("SKIP", skipped),
            ("BLOCKED", blocked),
            ("Tỉ lệ PASS", passRate)
        };

        var row = 3;
        foreach (var (label, val) in meta)
        {
            ws.Cell(row, 1).Value = label;
            ws.Cell(row, 1).Style.Font.SetBold();
            var valCell = ws.Cell(row, 2);
            if (val is int i) valCell.Value = i;
            else if (val is double d)
            {
                valCell.Value = d;
                valCell.Style.NumberFormat.Format = "0.0%";
            }
            else valCell.Value = val.ToString();

            if (label == "PASS") valCell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#D1FAE5"));
            if (label == "FAIL" && failed > 0) valCell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#FEE2E2"));
            if (label == "BLOCKED" && blocked > 0) valCell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#FEF3C7"));
            row++;
        }

        row += 1;
        ws.Cell(row, 1).Value = "Thống kê theo Module";
        ws.Cell(row, 1).Style.Font.SetBold().Font.SetFontSize(12);
        row++;

        string[] modHeaders = ["Module", "Tổng", "PASS", "FAIL", "SKIP", "BLOCKED", "Tỉ lệ PASS"];
        for (int c = 0; c < modHeaders.Length; c++)
            ws.Cell(row, c + 1).Value = modHeaders[c];
        StyleHeaderRow(ws.Range(row, 1, row, modHeaders.Length));
        row++;

        foreach (var grp in records.GroupBy(r => string.IsNullOrWhiteSpace(r.Module) ? r.FixtureName : r.Module).OrderBy(g => g.Key))
        {
            var gTotal = grp.Count();
            var gPass = grp.Count(x => x.Status == "PASS");
            var gFail = grp.Count(x => x.Status == "FAIL");
            var gSkip = grp.Count(x => x.Status == "SKIP");
            var gBlock = grp.Count(x => x.Status == "BLOCKED");
            ws.Cell(row, 1).Value = grp.Key;
            ws.Cell(row, 2).Value = gTotal;
            ws.Cell(row, 3).Value = gPass;
            ws.Cell(row, 4).Value = gFail;
            ws.Cell(row, 5).Value = gSkip;
            ws.Cell(row, 6).Value = gBlock;
            ws.Cell(row, 7).Value = gTotal == 0 ? 0.0 : (double)gPass / gTotal;
            ws.Cell(row, 7).Style.NumberFormat.Format = "0.0%";
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.Column(1).Width = Math.Max(ws.Column(1).Width, 24);
        ws.Column(2).Width = Math.Max(ws.Column(2).Width, 44);
    }

    private static void BuildTestCasesSheet(
        XLWorkbook wb,
        string sheetName,
        IReadOnlyList<TestRunRecord> records,
        bool includeErrorColumn)
    {
        var ws = wb.Worksheets.Add(sheetName);
        var headers = new List<string>
        {
            "Mã TC", "Module", "Use case", "Tên kịch bản", "Loại", "Ưu tiên",
            "Tiền điều kiện", "Các bước", "Dữ liệu", "Kết quả mong đợi",
            "Kết quả thực tế", "Trạng thái", "URL", "Thời gian chạy (ms)", "Ảnh minh chứng"
        };
        if (includeErrorColumn) headers.Add("Thông báo lỗi");

        for (int c = 0; c < headers.Count; c++)
            ws.Cell(1, c + 1).Value = headers[c];

        StyleHeaderRow(ws.Range(1, 1, 1, headers.Count));
        ws.SheetView.FreezeRows(1);

        var row = 2;
        foreach (var r in records)
        {
            ws.Cell(row, 1).Value = r.MaTc;
            ws.Cell(row, 2).Value = r.Module;
            ws.Cell(row, 3).Value = r.UseCase;
            ws.Cell(row, 4).Value = r.Scenario;
            ws.Cell(row, 5).Value = r.TestType;
            ws.Cell(row, 6).Value = r.Priority;
            ws.Cell(row, 7).Value = r.Precondition;
            ws.Cell(row, 8).Value = r.Steps;
            ws.Cell(row, 9).Value = r.TestData;
            ws.Cell(row, 10).Value = r.ExpectedResult;
            ws.Cell(row, 11).Value = r.ActualResult;

            var statusCell = ws.Cell(row, 12);
            statusCell.Value = r.Status;
            ApplyStatusStyle(statusCell, r.Status);

            var urlCell = ws.Cell(row, 13);
            urlCell.Value = r.Url;
            if (Uri.TryCreate(r.Url, UriKind.Absolute, out var uri))
                urlCell.SetHyperlink(new XLHyperlink(uri));

            ws.Cell(row, 14).Value = r.DurationMs;

            var lastImg = r.ScreenshotPaths.LastOrDefault(File.Exists);
            var imgCell = ws.Cell(row, 15);
            if (!string.IsNullOrWhiteSpace(lastImg))
            {
                var rel = TestReportCollector.ToRelativePath(lastImg);
                imgCell.Value = rel;
                imgCell.SetHyperlink(new XLHyperlink(rel));
                try
                {
                    ws.Row(row).Height = 68;
                    ws.AddPicture(lastImg)
                        .MoveTo(imgCell, 4, 4)
                        .WithSize(110, 62);
                }
                catch { }
            }

            if (includeErrorColumn)
                ws.Cell(row, 16).Value = r.ErrorMessage;

            ws.Range(row, 1, row, headers.Count).Style.Alignment.SetWrapText(true).Alignment.SetVertical(XLAlignmentVerticalValues.Top);
            row++;
        }

        ws.Range(1, 1, Math.Max(1, row - 1), headers.Count).SetAutoFilter();
        ws.Column(1).Width = 14;
        ws.Column(2).Width = 16;
        ws.Column(3).Width = 20;
        ws.Column(4).Width = 30;
        ws.Column(5).Width = 12;
        ws.Column(6).Width = 10;
        ws.Column(7).Width = 22;
        ws.Column(8).Width = 30;
        ws.Column(9).Width = 22;
        ws.Column(10).Width = 30;
        ws.Column(11).Width = 30;
        ws.Column(12).Width = 12;
        ws.Column(13).Width = 32;
        ws.Column(14).Width = 16;
        ws.Column(15).Width = 28;
        if (includeErrorColumn) ws.Column(16).Width = 40;
    }

    private static void BuildBugReportSheet(XLWorkbook wb, IReadOnlyList<BugRecord> bugs)
    {
        var ws = wb.Worksheets.Add("BugReport");
        string[] headers =
        [
            "Mã bug", "Mã TC", "Tiêu đề", "Mức độ", "Ưu tiên",
            "Bước tái hiện", "Mong đợi", "Thực tế", "Môi trường", "Ảnh", "Trạng thái"
        ];
        for (int c = 0; c < headers.Length; c++)
            ws.Cell(1, c + 1).Value = headers[c];

        StyleHeaderRow(ws.Range(1, 1, 1, headers.Length));
        ws.SheetView.FreezeRows(1);

        var row = 2;
        foreach (var b in bugs)
        {
            ws.Cell(row, 1).Value = b.BugId;
            ws.Cell(row, 2).Value = b.MaTc;
            ws.Cell(row, 3).Value = b.Title;
            ws.Cell(row, 4).Value = b.Severity;
            ws.Cell(row, 5).Value = b.Priority;
            ws.Cell(row, 6).Value = b.StepsToReproduce;
            ws.Cell(row, 7).Value = b.Expected;
            ws.Cell(row, 8).Value = b.Actual;
            ws.Cell(row, 9).Value = b.Environment;
            if (!string.IsNullOrWhiteSpace(b.ScreenshotPath) && File.Exists(b.ScreenshotPath))
            {
                var rel = TestReportCollector.ToRelativePath(b.ScreenshotPath);
                ws.Cell(row, 10).Value = rel;
                ws.Cell(row, 10).SetHyperlink(new XLHyperlink(rel));
            }
            ws.Cell(row, 11).Value = b.Status;
            ws.Range(row, 1, row, headers.Length).Style.Alignment.SetWrapText(true);
            row++;
        }

        ws.Range(1, 1, Math.Max(1, row - 1), headers.Length).SetAutoFilter();
        ws.Columns().AdjustToContents();
    }

    private static void BuildTraceabilitySheet(XLWorkbook wb, IReadOnlyList<TestRunRecord> records)
    {
        var ws = wb.Worksheets.Add("TruyVet");
        string[] headers = ["Yêu cầu đề / chức năng", "Mã TC", "Module", "Kịch bản", "Trạng thái"];
        for (int c = 0; c < headers.Length; c++)
            ws.Cell(1, c + 1).Value = headers[c];

        StyleHeaderRow(ws.Range(1, 1, 1, headers.Length));
        ws.SheetView.FreezeRows(1);

        var row = 2;
        foreach (var r in records)
        {
            ws.Cell(row, 1).Value = string.IsNullOrWhiteSpace(r.Requirement) ? r.UseCase : r.Requirement;
            ws.Cell(row, 2).Value = r.MaTc;
            ws.Cell(row, 3).Value = r.Module;
            ws.Cell(row, 4).Value = r.Scenario;
            var st = ws.Cell(row, 5);
            st.Value = r.Status;
            ApplyStatusStyle(st, r.Status);
            row++;
        }

        ws.Range(1, 1, Math.Max(1, row - 1), headers.Length).SetAutoFilter();
        ws.Columns().AdjustToContents();
    }

    private static void StyleHeaderRow(IXLRange range)
    {
        range.Style.Font.SetBold().Font.SetFontColor(XLColor.White);
        range.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0F2233"));
        range.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
            .Alignment.SetWrapText(true);
    }

    private static void ApplyStatusStyle(IXLCell cell, string status)
    {
        cell.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        switch (status.ToUpperInvariant())
        {
            case "PASS":
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#D1FAE5"))
                    .Font.SetFontColor(XLColor.FromHtml("#065F46"));
                break;
            case "FAIL":
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#FEE2E2"))
                    .Font.SetFontColor(XLColor.FromHtml("#991B1B"));
                break;
            case "BLOCKED":
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#FEF3C7"))
                    .Font.SetFontColor(XLColor.FromHtml("#92400E"));
                break;
            default:
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#E5E7EB"))
                    .Font.SetFontColor(XLColor.FromHtml("#374151"));
                break;
        }
    }
}

using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed class BookingDetailsPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _statusPill = By.CssSelector("main .mb-3 .sb-pill");
    private readonly By _orderCode = By.CssSelector("main .mb-3 p strong");
    private readonly By _countdown = By.Id("countdown");
    private readonly By _cancelSummary = By.CssSelector("details.editor-section summary");
    private readonly By _cancelReasonInput = By.CssSelector("details.editor-section input[name='Reason']");
    private readonly By _cancelSubmitBtn = By.CssSelector("details.editor-section form button");
    private readonly By _confirmModal = By.Id("sbConfirmModal");
    private readonly By _confirmOkBtn = By.Id("sbConfirmOk");
    private readonly By _confirmCancelBtn = By.CssSelector("#sbConfirmModal [data-bs-dismiss='modal'].btn-outline-secondary");
    private readonly By _mainContent = By.Id("main-content");

    public BookingDetailsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public BookingDetailsPage MoDon(long orderId)
    {
        MoDuongDan($"/Bookings/Details/{orderId}");
        TimHienThi(_heading);
        return this;
    }

    public long LayOrderIdTuUrl()
    {
        var m = Regex.Match(Driver.Url, @"/Bookings/Details/(\d+)", RegexOptions.IgnoreCase);
        return m.Success && long.TryParse(m.Groups[1].Value, out var id) ? id : 0;
    }

    public string LayMaDatSan() => TimHienThi(_orderCode).Text.Trim();
    public string LayTrangThaiDon() => TimHienThi(_statusPill).Text.Trim();
    public bool CoDemNguoc() => Driver.FindElements(_countdown).Any(e => e.Displayed);
    public string LayNoiDungChinh() => TimHienThi(_mainContent).Text;

    public bool CoTheHuyChuaThuTien() => Driver.FindElements(_cancelSummary).Any(e => e.Displayed);

    public BookingDetailsPage HuyDonChuaThuTien(string lyDo)
    {
        if (!CoTheHuyChuaThuTien()) return this;

        MoKhungHuyDon();
        Nhap(_cancelReasonInput, lyDo);

        var submitBtn = Tim(_cancelSubmitBtn);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", submitBtn);
        submitBtn.Click();

        Wait.Until(d =>
        {
            var modal = d.FindElements(_confirmModal).FirstOrDefault();
            return modal is not null && modal.Displayed && (modal.GetAttribute("class")?.Contains("show") ?? false);
        });

        Tim(_confirmOkBtn).Click();
        ChoTrangSanSang();
        Wait.Until(d =>
            d.FindElements(_statusPill).FirstOrDefault()?.Text.Contains("Đã hủy", StringComparison.OrdinalIgnoreCase) ?? false);
        return this;
    }

    public BookingDetailsPage BamHuyTrenModalXacNhan(string lyDo)
    {
        MoKhungHuyDon();
        Nhap(_cancelReasonInput, lyDo);

        var submitBtn = Tim(_cancelSubmitBtn);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", submitBtn);
        submitBtn.Click();

        Wait.Until(d =>
        {
            var modal = d.FindElements(_confirmModal).FirstOrDefault();
            return modal is not null && modal.Displayed && (modal.GetAttribute("class")?.Contains("show") ?? false);
        });

        Tim(_confirmCancelBtn).Click();
        Wait.Until(d =>
        {
            var modal = d.FindElements(_confirmModal).FirstOrDefault();
            return modal is null || !(modal.GetAttribute("class")?.Contains("show") ?? false);
        });
        return this;
    }

    private void MoKhungHuyDon()
    {
        var summary = TimHienThi(_cancelSummary);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "const details = arguments[0].closest('details'); if (details && !details.open) { details.open = true; } arguments[0].scrollIntoView({behavior:'instant', block:'center'});",
            summary);
    }
}

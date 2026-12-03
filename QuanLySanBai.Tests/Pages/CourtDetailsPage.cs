using System.Globalization;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed record OpenSlotInfo(int SlotId, string TimeRange, decimal Price, decimal Deposit);

public sealed class CourtDetailsPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _addressLine = By.CssSelector("main .col-lg-7 p.text-muted");
    private readonly By _datePicker = By.Id("datePicker");
    private readonly By _slotCards = By.CssSelector(".slot-card");
    private readonly By _openSlotCards = By.CssSelector(".slot-card.is-open");
    private readonly By _mySlotCards = By.CssSelector(".slot-card.is-mine");
    private readonly By _noOpenBanner = By.CssSelector(".sb-soft-banner");
    private readonly By _slotLoginLink = By.CssSelector(".slot-card a[href*='/Account/Login']");
    private readonly By _openBookingButtons = By.CssSelector("[data-open-booking]");
    private readonly By _bookingModal = By.Id("bookingModal");
    private readonly By _taiQuayRadio = By.CssSelector("input[name='bmMethod'][value='TAI_QUAY']");
    private readonly By _bmNote = By.Id("bmNote");
    private readonly By _bmSubmitBtn = By.Id("bmSubmitBtn");
    private readonly By _galleryTrigger = By.Id("courtGalleryZoomTrigger");
    private readonly By _lightboxModal = By.Id("courtLightboxModal");
    private readonly By _lightboxCloseBtn = By.CssSelector("#courtLightboxModal .btn-close");
    private readonly By _policyDetails = By.CssSelector("details.config-section");
    private readonly By _policySummary = By.CssSelector("details.config-section summary");

    public CourtDetailsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public CourtDetailsPage MoTrang(string detailsUrl)
    {
        Driver.Navigate().GoToUrl(detailsUrl);
        ChoTrangSanSang();
        TimHienThi(_heading);
        return this;
    }

    public string LayTenSan() => TimHienThi(_heading).Text.Trim();
    public string LayDiaChiCoSo() => Driver.FindElements(_addressLine).FirstOrDefault()?.Text.Trim() ?? "";
    public string LayNgayDangChon() => Tim(_datePicker).GetAttribute("value") ?? "";
    public int DemTongSoKhung() => Driver.FindElements(_slotCards).Count;
    public int DemKhungTrong() => Driver.FindElements(_openSlotCards).Count;
    public int DemKhungCuaToi() => Driver.FindElements(_mySlotCards).Count;
    public bool CoBannerHetKhungTrong() => Driver.FindElements(_noOpenBanner).Any(e => e.Displayed);

    public CourtDetailsPage DoiNgay(DateOnly ngayMoi)
    {
        GanNgayBangJs(_datePicker, ngayMoi);
        ChoUrlChua($"date={ngayMoi:yyyy-MM-dd}");
        ChoTrangSanSang();
        TimHienThi(_heading);
        return this;
    }

    public string LayHrefDangNhapTrenKhungTrong() =>
        TimHienThi(_slotLoginLink).GetAttribute("href") ?? "";

    public string LayTextNutDangNhapTrenKhungTrong() =>
        TimHienThi(_slotLoginLink).Text.Trim();

    public LoginPage BamDangNhapDeDatSan()
    {
        var link = Tim(_slotLoginLink);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", link);
        link.Click();
        ChoUrlChua("/Account/Login");
        ChoTrangSanSang();
        return new LoginPage(Driver, BaseUrl, TimeoutSeconds);
    }

    public bool MoVaDongLightboxAnh()
    {
        var trigger = Tim(_galleryTrigger);
        trigger.Click();
        var opened = Wait.Until(d =>
        {
            var modal = d.FindElements(_lightboxModal).FirstOrDefault();
            return modal is not null && modal.Displayed && (modal.GetAttribute("class")?.Contains("show") ?? false);
        });
        if (!opened) return false;

        Tim(_lightboxCloseBtn).Click();
        Wait.Until(d =>
        {
            var modal = d.FindElements(_lightboxModal).FirstOrDefault();
            return modal is null || !(modal.GetAttribute("class")?.Contains("show") ?? false);
        });
        return true;
    }

    public string MoChinhSachHuyDoi()
    {
        if (!Driver.FindElements(_policyDetails).Any()) return "";
        var summary = TimHienThi(_policySummary);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "const d = arguments[0].closest('details'); if (d && !d.open) d.open = true; arguments[0].scrollIntoView({behavior:'instant', block:'center'});",
            summary);
        return Driver.FindElements(_policyDetails).FirstOrDefault()?.Text.Trim() ?? "";
    }

    public IReadOnlyList<OpenSlotInfo> LayCacKhungTrongCoTheDat()
    {
        var buttons = Driver.FindElements(_openBookingButtons);
        var list = new List<OpenSlotInfo>(buttons.Count);
        foreach (var btn in buttons)
        {
            var slotId = int.TryParse(btn.GetAttribute("data-slot-id"), out var sid) ? sid : 0;
            var time = btn.GetAttribute("data-time") ?? "";
            var price = decimal.TryParse(btn.GetAttribute("data-price"), CultureInfo.InvariantCulture, out var p) ? p : 0m;
            var deposit = decimal.TryParse(btn.GetAttribute("data-deposit"), CultureInfo.InvariantCulture, out var d) ? d : 0m;
            list.Add(new OpenSlotInfo(slotId, time, price, deposit));
        }
        return list;
    }

    public OpenSlotInfo MoModalDatKhungTrongDauTien()
    {
        var slots = LayCacKhungTrongCoTheDat();
        if (slots.Count == 0)
            throw new InvalidOperationException("Khong con khung gio trong de dat tren san nay.");

        var first = slots[0];
        var btn = Wait.Until(d =>
        {
            var found = d.FindElements(_openBookingButtons)
                .FirstOrDefault(e => e.GetAttribute("data-slot-id") == first.SlotId.ToString(CultureInfo.InvariantCulture));
            return found is not null && found.Displayed && found.Enabled ? found : null;
        })!;

        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", btn);
        btn.Click();

        Wait.Until(d =>
        {
            var modal = d.FindElements(_bookingModal).FirstOrDefault();
            return modal is not null && modal.Displayed && (modal.GetAttribute("class")?.Contains("show") ?? false);
        });
        return first;
    }

    public BookingDetailsPage ChonTaiQuayVaXacNhan(string? ghiChu = null)
    {
        var radio = Wait.Until(d => d.FindElements(_taiQuayRadio).FirstOrDefault())!;
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", radio);

        if (!string.IsNullOrWhiteSpace(ghiChu))
            Nhap(_bmNote, ghiChu);

        Wait.Until(d =>
        {
            var btn = d.FindElements(_bmSubmitBtn).FirstOrDefault();
            return btn is not null && btn.Displayed && btn.Enabled
                && (btn.Text.Contains("tại quầy", StringComparison.OrdinalIgnoreCase) || btn.Text.Contains("giữ chỗ", StringComparison.OrdinalIgnoreCase));
        });

        Tim(_bmSubmitBtn).Click();
        ChoUrlChua("/Bookings/Details/");
        ChoTrangSanSang();
        return new BookingDetailsPage(Driver, BaseUrl, TimeoutSeconds);
    }
}

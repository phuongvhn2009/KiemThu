using System.Globalization;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Pages;

public sealed record OpenSlotInfo(int SlotId, string TimeRange, decimal Price, decimal Deposit);

public sealed class CourtDetailsPage : BasePage
{
    private readonly By _heading = By.CssSelector("main h1");
    private readonly By _datePicker = By.Id("datePicker");
    private readonly By _slotCards = By.CssSelector(".slot-card");
    private readonly By _openBookingButtons = By.CssSelector("[data-open-booking]");
    private readonly By _bookingModal = By.Id("bookingModal");
    private readonly By _taiQuayRadio = By.CssSelector("input[name='bmMethod'][value='TAI_QUAY']");
    private readonly By _bmNote = By.Id("bmNote");
    private readonly By _bmSubmitBtn = By.Id("bmSubmitBtn");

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
    public string LayNgayDangChon() => Tim(_datePicker).GetAttribute("value") ?? "";
    public int DemTongSoKhung() => Driver.FindElements(_slotCards).Count;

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

        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", btn);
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

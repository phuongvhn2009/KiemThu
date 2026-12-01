using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public sealed record CourtCardInfo(string TenSan, string CoSo, string DiaChi, string DetailsHref);
public sealed record QuickSlotItem(int SlotId, string TimeText, decimal Price, decimal Deposit);

public sealed class CourtsPage : BasePage
{
    private readonly By _filterSport = By.Id("filterSport");
    private readonly By _filterArea = By.Id("filterArea");
    private readonly By _filterDate = By.Id("filterDate");
    private readonly By _submitBtn = By.CssSelector("form[method='get'] button[type='submit']");
    private readonly By _courtCards = By.CssSelector(".sb-court-list-card");
    private readonly By _sportChips = By.CssSelector(".sb-sport-chip");
    private readonly By _activeChip = By.CssSelector(".sb-sport-chip.is-active");
    private readonly By _emptyState = By.CssSelector(".empty-state");
    private readonly By _cardTitle = By.CssSelector("h3");
    private readonly By _cardFacility = By.CssSelector(".small.fw-semibold");
    private readonly By _cardAddress = By.CssSelector(".small.text-muted");
    private readonly By _cardDetailsLink = By.CssSelector("a[href*='/Courts/Details/']");
    private readonly By _cardViewSlotsLink = By.CssSelector("a[href*='selectedCourtId=']");
    private readonly By _quickSlotPanel = By.Id("quickSlotPanel");
    private readonly By _quickSlotRows = By.CssSelector("#quickSlotPanel [data-quick-slot]");
    private readonly By _qsTime = By.Id("qsTime");
    private readonly By _qsPrice = By.Id("qsPrice");
    private readonly By _qsDeposit = By.Id("qsDeposit");
    private readonly By _quickBookForm = By.Id("quickBookForm");
    private readonly By _qsPaymentChoice = By.Id("qsPaymentChoice");
    private readonly By _qsNote = By.Id("qsNote");
    private readonly By _quickBookSubmit = By.CssSelector("#quickBookForm button[type='submit']");

    public CourtsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public CourtsPage MoTrang(DateOnly? date = null)
    {
        var path = date.HasValue ? $"/Courts?date={date.Value:yyyy-MM-dd}" : "/Courts";
        MoDuongDan(path);
        Tim(_filterSport);
        return this;
    }

    public CourtsPage MoTrangVoiQuery(string query)
    {
        var q = query.StartsWith('?') ? query : "?" + query;
        MoDuongDan("/Courts" + q);
        Tim(_filterSport);
        return this;
    }

    public CourtsPage LocSan(string? tenMon = null, string? khuVuc = null, DateOnly? ngay = null)
    {
        if (!string.IsNullOrWhiteSpace(tenMon))
            new SelectElement(Tim(_filterSport)).SelectByText(tenMon);
        if (khuVuc is not null)
            Nhap(_filterArea, khuVuc);
        if (ngay.HasValue)
            GanNgayBangJs(_filterDate, ngay.Value);

        var oldFilter = Tim(_filterSport);
        Tim(_submitBtn).Click();
        Wait.Until(d =>
        {
            try { var enabled = oldFilter.Enabled; return false; }
            catch (StaleElementReferenceException) { return true; }
        });
        ChoTrangSanSang();
        Tim(_filterSport);
        return this;
    }

    public CourtsPage BamChipMon(string tenMon)
    {
        var chip = Wait.Until(d => d.FindElements(_sportChips)
            .FirstOrDefault(e => e.Displayed && e.Text.Trim().Equals(tenMon, StringComparison.OrdinalIgnoreCase)))
            ?? throw new InvalidOperationException($"Khong tim thay chip mon '{tenMon}'.");
        chip.Click();
        ChoTrangSanSang();
        Tim(_filterSport);
        return this;
    }

    public IReadOnlyList<(string Text, string Href)> LayDanhSachChipMon() =>
        Driver.FindElements(_sportChips)
            .Select(e => (e.Text.Trim(), e.GetAttribute("href") ?? ""))
            .ToList();

    public CourtsPage BamXemKhungGioSanTiepTheo()
    {
        var link = Driver.FindElements(_cardViewSlotsLink).FirstOrDefault(e => e.Displayed);
        if (link is null) return this;
        link.Click();
        ChoTrangSanSang();
        Tim(_filterSport);
        return this;
    }

    public IReadOnlyList<CourtCardInfo> LayDanhSachSan()
    {
        var cards = Driver.FindElements(_courtCards);
        var list = new List<CourtCardInfo>(cards.Count);
        foreach (var card in cards)
        {
            var title = card.FindElements(_cardTitle).FirstOrDefault()?.Text.Trim() ?? "";
            var facility = card.FindElements(_cardFacility).FirstOrDefault()?.Text.Trim() ?? "";
            var address = card.FindElements(_cardAddress).FirstOrDefault()?.Text.Trim() ?? "";
            var href = card.FindElements(_cardDetailsLink).FirstOrDefault()?.GetAttribute("href") ?? "";
            list.Add(new CourtCardInfo(title, facility, address, href));
        }
        return list;
    }

    public bool CoThongBaoKhongCoSan() =>
        Driver.FindElements(_emptyState).Any(e => e.Displayed);

    public string LayNoiDungRong() =>
        Driver.FindElements(_emptyState).FirstOrDefault()?.Text.Trim() ?? "";

    public string LayChipDangChon() =>
        Driver.FindElements(_activeChip).FirstOrDefault()?.Text.Trim() ?? "";

    public string LayMonDangChon() =>
        new SelectElement(Tim(_filterSport)).SelectedOption.Text.Trim();

    public string LayGiaTriKhuVuc() => Tim(_filterArea).GetAttribute("value") ?? "";
    public string LayGiaTriNgay() => Tim(_filterDate).GetAttribute("value") ?? "";

    public IReadOnlyList<QuickSlotItem> LayCacKhungBangNhanh()
    {
        if (!Driver.FindElements(_quickSlotPanel).Any()) return [];
        var rows = Driver.FindElements(_quickSlotRows);
        var list = new List<QuickSlotItem>(rows.Count);
        foreach (var r in rows)
        {
            var slotId = int.TryParse(r.GetAttribute("data-slot-id"), out var sid) ? sid : 0;
            var time = r.GetAttribute("data-time") ?? "";
            var price = decimal.TryParse(r.GetAttribute("data-price"), CultureInfo.InvariantCulture, out var p) ? p : 0m;
            var dep = decimal.TryParse(r.GetAttribute("data-deposit"), CultureInfo.InvariantCulture, out var d) ? d : 0m;
            list.Add(new QuickSlotItem(slotId, time, price, dep));
        }
        return list;
    }

    public CourtsPage ChonKhungBangNhanh(int slotId)
    {
        var row = Wait.Until(d => d.FindElements(_quickSlotRows)
            .FirstOrDefault(e => e.GetAttribute("data-slot-id") == slotId.ToString(CultureInfo.InvariantCulture)))!;
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", row);
        row.Click();
        return this;
    }

    public string LayGioBangNhanh() => TimHienThi(_qsTime).Text.Trim();
    public string LayGiaBangNhanh() => TimHienThi(_qsPrice).Text.Trim();
    public string LayCocBangNhanh() => TimHienThi(_qsDeposit).Text.Trim();

    public bool CoFormDatNhanh() => Driver.FindElements(_quickBookForm).Any(e => e.Displayed);

    public BookingDetailsPage DatNhanhTaiQuay(string ghiChu)
    {
        new SelectElement(Tim(_qsPaymentChoice)).SelectByValue("TAI_QUAY");
        Nhap(_qsNote, ghiChu);
        var btn = Tim(_quickBookSubmit);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({behavior:'instant', block:'center'});", btn);
        btn.Click();
        ChoUrlChua("/Bookings/Details/");
        ChoTrangSanSang();
        return new BookingDetailsPage(Driver, BaseUrl, TimeoutSeconds);
    }

    public bool CoAlertTrinhDuyet()
    {
        try
        {
            Driver.SwitchTo().Alert();
            return true;
        }
        catch (NoAlertPresentException)
        {
            return false;
        }
    }

    public CourtDetailsPage MoChiTietSanDauTien(DateOnly? ngay = null)
    {
        var first = LayDanhSachSan().FirstOrDefault()
            ?? throw new InvalidOperationException("Khong co san nao trong danh sach /Courts.");
        var target = first.DetailsHref;
        if (ngay.HasValue && !target.Contains("date=", StringComparison.OrdinalIgnoreCase))
            target += (target.Contains('?') ? "&" : "?") + $"date={ngay.Value:yyyy-MM-dd}";
        return new CourtDetailsPage(Driver, BaseUrl, TimeoutSeconds).MoTrang(target);
    }
}

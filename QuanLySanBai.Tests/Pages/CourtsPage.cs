using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace QuanLySanBai.Tests.Pages;

public sealed record CourtCardInfo(string TenSan, string CoSo, string DiaChi, string DetailsHref);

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

    public CourtsPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 25)
        : base(driver, baseUrl, timeoutSeconds) { }

    public CourtsPage MoTrang(DateOnly? date = null)
    {
        var path = date.HasValue ? $"/Courts?date={date.Value:yyyy-MM-dd}" : "/Courts";
        MoDuongDan(path);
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

        Tim(_submitBtn).Click();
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

    public int DemSoChipMon() => Driver.FindElements(_sportChips).Count;

    public string LayGiaTriKhuVuc() => Tim(_filterArea).GetAttribute("value") ?? "";

    public CourtDetailsPage MoChiTietSanDauTien(DateOnly? ngay = null)
    {
        var first = LayDanhSachSan().FirstOrDefault()
            ?? throw new InvalidOperationException("Khong co san nao trong danh sach /Courts.");
        var target = first.DetailsHref;
        if (ngay.HasValue && !target.Contains("date=", StringComparison.OrdinalIgnoreCase))
            target += (target.Contains('?') ? "&" : "?") + $"date={ngay.Value:yyyy-MM-dd}";
        Driver.Navigate().GoToUrl(target);
        ChoTrangSanSang();
        return new CourtDetailsPage(Driver, BaseUrl, TimeoutSeconds);
    }
}

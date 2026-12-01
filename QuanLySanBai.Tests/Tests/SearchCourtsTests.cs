using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Search")]
public sealed class SearchCourtsTests : BaseTest
{
    [Test, Category("Smoke"), Category("CI")]
    [Description("Mo /Courts hien thi danh sach san cong khai gom ten, dia chi va link xem lich")]
    [TestMeta(
        maTc: "SEARCH_01",
        module: "Tìm sân",
        useCase: "UC01 - Xem danh sách sân công khai",
        testType: "Positive",
        priority: "P0",
        precondition: "Web đang hoạt động, có ít nhất 1 sân đã duyệt",
        steps: "1. Mở /Courts\n2. Đọc danh sách thẻ sân .sb-court-list-card",
        testData: "URL /Courts (không bộ lọc)",
        expectedResult: "Có >= 1 thẻ sân; mỗi thẻ có tên sân, địa chỉ và link /Courts/Details/{id}",
        requirement: "Chức năng Tìm sân — Danh sách sân công khai")]
    public void SEARCH_01_MoTrangTimSan_HienThiDanhSachSanDayDu()
    {
        var courtsPage = new CourtsPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        courtsPage.MoTrang();

        var danhSach = courtsPage.LayDanhSachSan();
        Assert.That(courtsPage.Url, Does.Contain("/Courts"));
        Assert.That(danhSach, Is.Not.Empty, "Trang /Courts phai hien thi it nhat 1 san.");

        foreach (var san in danhSach)
        {
            Assert.That(san.TenSan, Is.Not.Empty, "The san phai co ten.");
            Assert.That(san.DiaChi, Is.Not.Empty, "The san phai co dia chi.");
            Assert.That(san.DetailsHref, Does.Contain("/Courts/Details/"), "The san phai co link Xem lich va dat san.");
        }

        SetActualResult($"Hiển thị {danhSach.Count} sân công khai hợp lệ, đủ tên, địa chỉ và link chi tiết.");
    }
}

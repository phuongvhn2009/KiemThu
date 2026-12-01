using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Lab")]
public class AlertAndIframeTests : BaseTest
{
    [Test, Description("Xu ly JavaScript Alert (Accept) va kiem tra ket qua")]
    public void JsAlert_Accept_HienThiKetQuaDung()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("javascript_alerts");
        var alertText = page.MoJsAlert();
        Assert.That(alertText, Is.EqualTo("I am a JS Alert"));

        page.ChapNhanAlert();
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You successfully clicked an alert"));
    }

    [Test, Description("Xu ly JavaScript Confirm (Dismiss) va kiem tra ket qua Cancel")]
    public void JsConfirm_Dismiss_HienThiKetQuaCancel()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("javascript_alerts");
        var alertText = page.MoJsConfirm();
        Assert.That(alertText, Is.EqualTo("I am a JS Confirm"));

        page.TuChoiConfirm();
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You clicked: Cancel"));
    }

    [Test, Description("Xu ly JavaScript Prompt (nhap chuoi va Accept) va kiem tra ket qua")]
    public void JsPrompt_SendKeysVaAccept_HienThiChuoiDaNhap()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("javascript_alerts");
        var alertText = page.MoJsPrompt();
        Assert.That(alertText, Is.EqualTo("I am a JS prompt"));

        page.NhapVaChapNhanPrompt("Hello Lab 3");
        Assert.That(page.LayKetQuaAlert(), Is.EqualTo("You entered: Hello Lab 3"));
    }

    [Test, Description("Chuyen vao iframe, nhap noi dung va quay ve DefaultContent")]
    public void Iframe_GoChuVaQuayVeDefaultContent()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("iframe");
        var noiDung = page.NhapNoiDungVaoIframe("Hello Lab 3");
        Assert.That(noiDung, Is.EqualTo("Hello Lab 3"));

        Assert.That(page.LayTieuDeTrangChinh(), Does.Contain("iFrame"));
    }
}

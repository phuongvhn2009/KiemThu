using System.Net;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Utilities;

public sealed record HttpProbeResult(int StatusCode, string Location, string BodyPreview);

public static class HttpProbe
{
    public static HttpProbeResult Get(string fullUrl, IWebDriver? driverWithCookies = null, int timeoutSeconds = 20)
    {
        var handler = new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseCookies = true,
            CookieContainer = new CookieContainer()
        };

        if (driverWithCookies is not null && Uri.TryCreate(fullUrl, UriKind.Absolute, out var uri))
        {
            foreach (var c in driverWithCookies.Manage().Cookies.AllCookies)
            {
                try
                {
                    var domain = string.IsNullOrWhiteSpace(c.Domain) ? uri.Host : c.Domain.TrimStart('.');
                    handler.CookieContainer.Add(new System.Net.Cookie(c.Name, c.Value, c.Path ?? "/", domain));
                }
                catch { }
            }
        }

        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(timeoutSeconds) };
        using var resp = client.GetAsync(fullUrl).GetAwaiter().GetResult();
        var loc = resp.Headers.Location?.ToString() ?? "";
        var body = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        var preview = body.Length > 400 ? body[..400] : body;
        return new HttpProbeResult((int)resp.StatusCode, loc, preview);
    }
}

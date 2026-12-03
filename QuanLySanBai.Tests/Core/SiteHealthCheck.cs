using System.Net;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Core;

public static class SiteHealthCheck
{
    private static readonly object Sync = new();
    private static bool _checked;

    public static bool IsHealthy { get; private set; }
    public static string FailureReason { get; private set; } = "";

    public static void Reset()
    {
        lock (Sync)
        {
            _checked = false;
            IsHealthy = false;
            FailureReason = "";
        }
    }

    public static bool EnsureHealthy(TestConfig config)
    {
        if (_checked) return IsHealthy;
        lock (Sync)
        {
            if (_checked) return IsHealthy;
            var url = config.BaseUrl.TrimEnd('/') + "/Courts";
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(config.HealthCheckTimeoutSeconds) };
                using var response = http.GetAsync(url).GetAwaiter().GetResult();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    IsHealthy = true;
                    FailureReason = "";
                    Log.Info($"HealthCheck OK: {url} -> 200");
                }
                else
                {
                    IsHealthy = false;
                    FailureReason = $"BLOCKED: Web tra ve HTTP {(int)response.StatusCode} tai {url}";
                    Log.Error(FailureReason);
                }
            }
            catch (Exception ex)
            {
                IsHealthy = false;
                FailureReason = $"BLOCKED: Khong ket noi duoc web {url} ({ex.GetType().Name}: {ex.Message})";
                Log.Error(FailureReason);
            }
            _checked = true;
            return IsHealthy;
        }
    }
}

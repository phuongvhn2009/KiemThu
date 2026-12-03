using System.Diagnostics;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Core;

public static class AuthRateLimiter
{
    private static readonly object Gate = new();
    private static readonly Stopwatch Clock = Stopwatch.StartNew();
    private static long _lastAuthMs = long.MinValue;

    public static void WaitTurn(string actionName)
    {
        var minInterval = Math.Max(2100, ConfigReader.Load().AuthMinIntervalMs);
        lock (Gate)
        {
            var now = Clock.ElapsedMilliseconds;
            if (_lastAuthMs != long.MinValue)
            {
                var elapsed = now - _lastAuthMs;
                var remaining = minInterval - elapsed;
                if (remaining > 0)
                {
                    Log.Info($"AuthRateLimiter: gian nhip {remaining}ms truoc {actionName}");
                    using var waiter = new ManualResetEventSlim(false);
                    waiter.Wait((int)remaining);
                }
            }
            _lastAuthMs = Clock.ElapsedMilliseconds;
        }
    }
}

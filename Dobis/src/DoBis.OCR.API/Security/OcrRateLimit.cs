using System.Threading.RateLimiting;
using DoBis.OCR.API.Models;
using Microsoft.AspNetCore.RateLimiting;

namespace DoBis.OCR.API.Security;

/// <summary>At most <see cref="PermitsPerMinute"/> OCR calls per minute from one client IP; more get HTTP 429.</summary>
public static class OcrRateLimit
{
    public const string PolicyName = "ocr";
    public const int PermitsPerMinute = 20;

    public static IServiceCollection AddOcrRateLimit(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.AddPolicy(PolicyName, http => RateLimitPartition.GetFixedWindowLimiter(ClientIp(http), _ =>
                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = PermitsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponse.Fail("Too many requests. Wait a minute and try again."), ct);
            };
        });

    // The user's IP: Cloudflare puts it in CF-Connecting-IP, other proxies (e.g. Render) in X-Forwarded-For.
    private static string ClientIp(HttpContext http)
    {
        var cf = http.Request.Headers["CF-Connecting-IP"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(cf)) return cf.Trim();
        var forwarded = http.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0];
        if (!string.IsNullOrWhiteSpace(forwarded)) return forwarded.Trim();
        return http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}

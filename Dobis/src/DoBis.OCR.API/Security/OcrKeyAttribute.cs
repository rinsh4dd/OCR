using System.Security.Cryptography;
using System.Text;
using DoBis.OCR.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoBis.OCR.API.Security;

/// <summary>
/// Access by key: the caller sends the header X-OCR-KEY, which must equal the "OcrApiKey" setting
/// (appsettings.json, or the OcrApiKey environment variable on the server). An empty setting turns access off.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class OcrKeyAttribute : Attribute, IAuthorizationFilter
{
    public const string HeaderName = "X-OCR-KEY";

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var expected = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>()["OcrApiKey"];
        var sent = context.HttpContext.Request.Headers[HeaderName].FirstOrDefault();

        if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(sent) ||
            !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(sent), Encoding.UTF8.GetBytes(expected)))
        {
            context.Result = new ObjectResult(ApiResponse.Fail($"Unauthorized: missing or wrong {HeaderName} header."))
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }
    }
}

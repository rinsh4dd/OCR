using System.Text.Json.Serialization;
using DoBis.OCR.API.Middleware;
using DoBis.OCR.API.Models;
using DoBis.OCR.Application;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Application.Services;
using Microsoft.AspNetCore.Mvc;
using DoBis.OCR.Infrastructure;
using DoBis.OCR.Infrastructure.Helpers;
using Scalar.AspNetCore;

const string CorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Validation errors (e.g. no file sent) use the common ApiResponse shape too.
        o.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(err =>
                    string.IsNullOrEmpty(e.Key) ? err.ErrorMessage : $"{e.Key}: {err.ErrorMessage}"))
                .ToList();

            // Upload over the size limit surfaces here as a form-read error.
            if (errors.Any(e => e.Contains("Request body too large", StringComparison.OrdinalIgnoreCase)))
            {
                var maxMb = DocumentOcrService.MaxFileSizeBytes / 1024 / 1024;
                return new ObjectResult(ApiResponse.Fail($"File is too large. Max size is {maxMb} MB."))
                {
                    StatusCode = StatusCodes.Status413PayloadTooLarge
                };
            }

            return new BadRequestObjectResult(ApiResponse.Fail("Validation failed.", errors));
        };
    });

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "DoBis OCR";
        document.Info.Description = "Upload a passport, ID card or any document image and get its details as JSON. " +
                                    "Two engines: PaddleOCR and Tesseract.";
        return Task.CompletedTask;
    });
});

// React (or any frontend) origins allowed to call the API.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p => p
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Load the OCR models at startup (not on the first request), so a bad
// config fails fast and the first OCR call is not slow.
// Then run each engine once: the first inference is much slower than the rest.
var warmUpImage = ImageHelper.CreateWarmUpImage();
foreach (var engine in app.Services.GetServices<IOcrEngine>())
    await engine.RecognizeAsync(warmUpImage);

// OpenAPI + Swagger UI — available in all environments so Render can be tested
app.MapOpenApi();
app.MapScalarApiReference(o => o.WithTitle("DoBis OCR"));   // /scalar

// Health check — used by Render and load balancers
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    timestamp = DateTime.UtcNow,
    engines = new[] { "PaddleOcr", "Tesseract" },
})).ExcludeFromDescription();

app.UseCors(CorsPolicy);
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();

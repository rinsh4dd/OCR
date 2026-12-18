using DoBis.OCR.Application.Extraction;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Application.Parsers;
using DoBis.OCR.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DoBis.OCR.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Stateless and thread-safe: one instance each.
        services.AddSingleton<MrzParser>();
        services.AddSingleton<FieldExtractor>();
        services.AddSingleton<DocumentClassifier>();
        services.AddSingleton<FieldResolver>();

        services.AddScoped<IDocumentOcrService, DocumentOcrService>();
        return services;
    }
}

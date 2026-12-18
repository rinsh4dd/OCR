using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Infrastructure.Documents;
using DoBis.OCR.Infrastructure.Ocr;
using DoBis.OCR.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DoBis.OCR.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PaddleOcrOptions>(configuration.GetSection(PaddleOcrOptions.SectionName));
        services.Configure<TesseractOptions>(configuration.GetSection(TesseractOptions.SectionName));

        services.AddSingleton<IDocumentReader, DocumentReader>();

        // Singletons: OCR models are heavy, load them once.
        services.AddSingleton<PaddleOcrEngine>();
        services.AddSingleton<TesseractOcrEngine>();
        services.AddSingleton<IOcrEngine>(sp => sp.GetRequiredService<PaddleOcrEngine>());
        services.AddSingleton<IOcrEngine>(sp => sp.GetRequiredService<TesseractOcrEngine>());
        return services;
    }
}

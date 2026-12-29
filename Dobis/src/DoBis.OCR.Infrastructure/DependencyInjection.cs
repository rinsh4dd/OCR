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

        services.AddSingleton<IDocumentReader, DocumentReader>();

        // Singleton: the OCR model is heavy, load it once.
        services.AddSingleton<PaddleOcrEngine>();
        services.AddSingleton<IOcrEngine>(sp => sp.GetRequiredService<PaddleOcrEngine>());
        return services;
    }
}

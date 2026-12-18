using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DoBis.OCR.API.Controllers;

/// <summary>Document extraction using PaddleOCR.</summary>
[Route("api/paddle-ocr")]
[Tags("PaddleOCR")]
public class PaddleOcrController(IDocumentOcrService documentOcrService) : OcrControllerBase(documentOcrService)
{
    protected override OcrEngineType Engine => OcrEngineType.PaddleOcr;
}

using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DoBis.OCR.API.Controllers;

/// <summary>Document extraction using Tesseract OCR.</summary>
[Route("api/tesseract-ocr")]
[Tags("Tesseract")]
public class TesseractOcrController(IDocumentOcrService documentOcrService) : OcrControllerBase(documentOcrService)
{
    protected override OcrEngineType Engine => OcrEngineType.Tesseract;
}

using DoBis.OCR.API.Models;
using DoBis.OCR.API.Security;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Application.Services;
using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DoBis.OCR.API.Controllers;

/// <summary>Shared upload logic. Each subclass picks its OCR engine.
/// Needs the X-OCR-KEY header and allows 20 calls per minute per IP.</summary>
[ApiController]
[OcrKey]
[EnableRateLimiting(OcrRateLimit.PolicyName)]
public abstract class OcrControllerBase(IDocumentOcrService documentOcrService) : ControllerBase
{
    protected abstract OcrEngineType Engine { get; }

    /// <summary>Upload a document image (passport, ID card or any document) and get its details as JSON.</summary>
    /// <response code="200">Document details extracted.</response>
    /// <response code="400">Missing, empty, unsupported or unreadable file.</response>
    /// <response code="401">Missing or wrong X-OCR-KEY header.</response>
    /// <response code="429">More than 20 calls in a minute from the same IP.</response>
    /// <response code="413">File is larger than 10 MB.</response>
    [HttpPost("extract")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(DocumentOcrService.MaxFileSizeBytes + 1024 * 1024)]
    [ProducesResponseType<ApiResponse<DocumentExtractionResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<DocumentExtractionResult>>> Extract(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var result = await documentOcrService.ExtractAsync(stream, file.FileName, Engine, ct);
        return Ok(ApiResponse<DocumentExtractionResult>.Ok(result, $"{result.DocumentType} details extracted."));
    }
}

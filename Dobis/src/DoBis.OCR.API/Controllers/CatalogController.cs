using DoBis.OCR.API.Models;
using DoBis.OCR.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace DoBis.OCR.API.Controllers;

/// <summary>The standard key list and the document types the API recognises.</summary>
[ApiController]
[Route("api/catalog")]
[Tags("Catalog")]
public class CatalogController : ControllerBase
{
    private static readonly CatalogResponse Catalog = new(
        DocumentTypeCatalog.All
            .Select(t => new DocumentTypeInfo(t.Type, t.Name, t.Category, t.ExpectedKeys))
            .ToList(),
        FieldCatalog.All);

    /// <summary>All document types (with the keys each one normally has) and all standard field keys (with their labels).</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<CatalogResponse>>(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<CatalogResponse>> Get() =>
        Ok(ApiResponse<CatalogResponse>.Ok(Catalog, "Document catalog."));
}

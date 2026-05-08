using CatalogService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICatalogService _catalogService;
    
    public CategoriesController(ICatalogService iCatalogService)
    {
        _catalogService = iCatalogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories([FromQuery] bool activeOnly = true)
    {
        var categories = await _catalogService.GetCategoriesAsync(activeOnly);
        return Ok(categories);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _catalogService.GetCategoryByIdAsync(id);
        return Ok(category);
    }
}
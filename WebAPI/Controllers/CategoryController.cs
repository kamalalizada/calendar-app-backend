using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CalendarApp.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound(new { message = "Category not found" });

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] Category category)
    {
        await _categoryService.AddAsync(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category category)
    {
        var existing = await _categoryService.GetByIdAsync(id);

        if (existing == null)
            return NotFound(new { message = "Category not found" });

        existing.Name = category.Name;
        existing.Type = category.Type;

        await _categoryService.UpdateAsync(existing);

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _categoryService.GetByIdAsync(id);

        if (existing == null)
            return NotFound(new { message = "Category not found" });

        await _categoryService.DeleteAsync(id);

        return Ok(new { message = "Deleted", id });
    }
}

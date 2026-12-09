using Domain.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController: ControllerBase
{
    private readonly CategoryRepository repository = new CategoryRepository();

    [HttpGet]
    public async Task<List<Category>> GetCategoriesAsync()
    {
        var categories = await repository.GetCategoriesAsync();
        return categories;
    }

    [HttpGet("{id:int}")]
    public async Task<Category> GetCategoryAsync(int id)
    {
        var category = await repository.GetCategoryAsync(id);
        return category;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategoryAsync(Category category)
    {
        await repository.AddCategoryAsync(category);
        return Ok("Added new category.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategoryAsync(int id)
    {
        await repository.DeleteCategoryAsync(id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategoryAsync(Category category)
    {
        await repository.UpdateCategoryAsync(category);
        return Ok();
    }
}

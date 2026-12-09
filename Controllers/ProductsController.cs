using Domain.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductRepository repository = new ProductRepository();

    [HttpGet]
    public async Task<List<Product>> GetProductsAsync()
    {
        var products = await repository.GetProductsAsync();
        return products;
    }

    [HttpGet("{id:int}")]
    public async Task<Product> GetProductAsync(int id)
    {
        var product = await repository.GetProductAsync(id);
        return product;
    }

    [HttpPost]
    public async Task<IActionResult> AddProductAsync(Product product)
    {
        await repository.AddProductAsync(product);
        return Ok("Added new product.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProductAsync(int id)
    {
        await repository.DeleteProductAsync(id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProductAsync(Product product)
    {
        await repository.UpdateProductAsync(product);
        return Ok();
    }
}

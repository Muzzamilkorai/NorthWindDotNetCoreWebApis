using dotnetCoreNorthwindApis.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace dotnetCoreNorthwindApis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly NorthwindContext _db;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(NorthwindContext db, ILogger<ProductsController> logger)
        {
            _db = db;
            _logger = logger;
        }


        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            _logger.LogInformation("Fetching products list");

            var products = await _db.Products
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.UnitPrice,
                    p.UnitsInStock
                })
                .ToListAsync();

            return Ok(products);
        }



        // GET: api/products/10
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            _logger.LogInformation("Product fetched. ProductId={ProductId}", id);
            var product = await _db.Products
                .AsNoTracking()
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.UnitPrice,
                    p.UnitsInStock
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { error = "Product not found" });

            return Ok(product);
        }

        //Create Product 
        public record CreateProductDto(string ProductName, decimal? UnitPrice, short? UnitsInStock, int? CategoryId);

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ProductName))
                return BadRequest(new { error = "ProductName is required" });

            var product = new Product
            {
                ProductName = dto.ProductName.Trim(),
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                CategoryId = dto.CategoryId
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, new
            {
                product.ProductId,
                product.ProductName,
                product.UnitPrice,
                product.UnitsInStock
            });
        }


        //Update Product
        public record UpdateProductDto(string ProductName, decimal? UnitPrice, short? UnitsInStock, int? CategoryId);

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound(new { error = "Product not found" });

            if (string.IsNullOrWhiteSpace(dto.ProductName))
                return BadRequest(new { error = "ProductName is required" });

            product.ProductName = dto.ProductName.Trim();
            product.UnitPrice = dto.UnitPrice;
            product.UnitsInStock = dto.UnitsInStock;
            product.CategoryId = dto.CategoryId;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        //Delete Product
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound(new { error = "Product not found" });

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return NoContent();
        }


    }
}

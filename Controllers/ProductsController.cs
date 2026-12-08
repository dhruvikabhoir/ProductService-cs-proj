using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository repo;
        private readonly IMemoryCache cache;
        private readonly int cacheMinutes;
        private const string CacheKey = "all_products";

        public ProductsController(ProductRepository repo, IMemoryCache cache, IConfiguration config)
        {
            this.repo = repo;
            this.cache = cache;
            cacheMinutes = config.GetValue<int>("Cache:ExpiryMinutes", 5); // 5 = default if missing
        }

        // GET /api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            // check the cache first, go to the database only if it's empty or expired
            if (!cache.TryGetValue(CacheKey, out List<Product>? products))
            {
                products = repo.GetProductsUsingDataSet();
                cache.Set(CacheKey, products, TimeSpan.FromMinutes(cacheMinutes));
            }

            return Ok(products);
        }

        // GET /api/products/3
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = repo.GetProductById(id);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        // POST /api/products
        [HttpPost]
        public IActionResult Create(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name) || p.Price <= 0)
                return BadRequest(new { message = "Name is required and Price must be greater than 0" });

            p.Id = repo.AddProduct(p);
            cache.Remove(CacheKey); // list changed, so old cached copy is wrong

            return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
        }

        // POST /api/products/order  (transaction demo)
        [HttpPost("order")]
        public IActionResult PlaceOrder(Order o)
        {
            bool ok = repo.PlaceOrder(o.ProductId, o.Qty);
            if (!ok)
                return BadRequest(new { message = "Order failed: product missing or not enough stock" });

            cache.Remove(CacheKey); // stock changed
            return Ok(new { message = "Order placed" });
        }

            // PUT /api/products/3
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product p)
        {
            p.Id = id;
            if (!repo.UpdateProduct(p))
                return NotFound(new { message = "Product not found" });

            cache.Remove(CacheKey);
            return Ok(p);
        }

        // DELETE /api/products/3
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!repo.DeleteProduct(id))
                return NotFound(new { message = "Product not found" });

            cache.Remove(CacheKey);
            return NoContent();
        }
    }
}
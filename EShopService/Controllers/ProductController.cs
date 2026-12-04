using Microsoft.AspNetCore.Mvc;
using EShopService.Models;

namespace EShopService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private static List<Product> products = new List<Product>();

        // GET: api/Product
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            return products.Where(p => !p.Deleted).ToList();
        }

        // GET: api/Product/5
        [HttpGet("{id}")]
        public ActionResult<Product> GetProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id && !p.Deleted);

            if (product == null)
                return NotFound();

            return product;
        }

        // POST: api/Product
        [HttpPost]
        public ActionResult<Product> CreateProduct(Product product)
        {
            product.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
            product.Created_at = DateTime.Now;
            product.Created_by = Guid.NewGuid();

            products.Add(product);

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/Product/5
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == id && !p.Deleted);

            if (product == null)
                return NotFound();

            product.Name = updatedProduct.Name;
            product.Description = updatedProduct.Description;
            product.Ean = updatedProduct.Ean;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;
            product.Sku = updatedProduct.Sku;
            product.Category = updatedProduct.Category;

            product.Updated_at = DateTime.Now;
            product.Updated_by = Guid.NewGuid();

            return NoContent();
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id && !p.Deleted);

            if (product == null)
                return NotFound();

            product.Deleted = true;

            return NoContent();
        }
    }
}
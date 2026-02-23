


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;

        public ProductController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }

        #region GetProduct
        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProduct()
        { 
            var products = await _context.Products
                .Include(p => p.User)
                .Include(p => p.Category)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                   
                    p.ImageUrl,
                    p.CategoryId,
                    CategoryName = p.Category.CategoryName,
                    p.Price,
                    p.Description,
                    p.Quantity,
                    p.UserId,
                    p.IsActive,
                    p.Created,
                    p.Modified,
                    UserName = p.User.UserName
                })
                .ToListAsync();

            return Ok(products);
        }

        #endregion


        #region GetProductById
        // GET: api/Product/{ProductsID}
        [HttpGet("{ProductsID}")]
        public async Task<ActionResult<Product>> GetProductsById(int ProductsID)
        {
            var product = await _context.Products.FindAsync(ProductsID);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        #endregion

        #region DeleteById

        // DELETE: api/Product/{ProductsID}
        [HttpDelete("{ProductsID}")]
        public async Task<IActionResult> DeleteProductsById(int ProductsID)
        {
            var product = await _context.Products.FindAsync(ProductsID);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion

        #region InsertProduct
        // POST: api/Product
        [HttpPost]
        public async Task<IActionResult> InsertProducts([FromBody] Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductsById), new { ProductsID = product.ProductId }, product);
        }
        #endregion


        #region UpdateProduct
        // PUT: api/Product/{ProductID}
        [HttpPut("{ProductID}")]
        public async Task<IActionResult> UpdateProduct(int ProductID, [FromBody] Product product)
        {
            if (ProductID != product.ProductId)
                return BadRequest("ProductID does not match.");

            var existingProduct = await _context.Products.FindAsync(ProductID);
            if (existingProduct == null)
                return NotFound();

            // Update fields
            existingProduct.ProductName = product.ProductName;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.IsActive = product.IsActive;
            existingProduct.UserId = product.UserId;
            
            existingProduct.Created = product.Created;
            existingProduct.Modified = product.Modified;

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                existingProduct.ImageUrl = product.ImageUrl;
            }


            //_context.Products.Update(existingProduct);
            _context.Entry(existingProduct).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region ProductTop10
        // GET: api/Product/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductTop10()
        {
            var topProducts = await _context.Products
                .OrderByDescending(p => p.ProductId)
                .Take(10)
                .ToListAsync();

            return Ok(topProducts);
        }
        #endregion

        #region Filter
        // GET: api/Product/filter?categoryName=Pizza&categoryId=2
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Product>>> Filter([FromQuery] string? categoryName)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(categoryName))
                query = query.Where(p => p.Category.CategoryName == categoryName);

            //if (categoryId.HasValue)
            //    query = query.Where(p => p.CategoryId == categoryId);

            return await query.ToListAsync();
        }
        #endregion

        #region DropDown
        // GET: api/Category/dropdown
        [HttpGet("dropdown/Category")]
        public async Task<ActionResult<IEnumerable<object>>> GetCategory()
        {
            return await _context.Categories
                .Select(c => new { c.CategoryId, c.CategoryName })
                .ToListAsync();
        }

        // GET: api/user/dropdown
        [HttpGet("dropdown/User")]
        public async Task<ActionResult<IEnumerable<object>>> GetUser()
        {
            return await _context.Users
                .Select(c => new { c.UserId, c.UserName })
                .ToListAsync();
        }

        #endregion


    }
}




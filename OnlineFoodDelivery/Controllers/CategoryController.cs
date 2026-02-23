using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;


namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;

        public CategoryController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }

        #region GetCategory
        //GET: api/Category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategory()
        {
            //var categories = await _context.Categories.Include(c => c.User).
            //    Select(c => new
            //    {
            //        c.CategoryId,
            //        c.CategoryName,
            //        c.IsActive,
            //        c.ImageUrl,
            //        c.UserId,
            //        UserName = c.User.UserName, // Include User name
            //        c.Created,
            //        c.Modified
            //    })
            //    .ToListAsync();
            //return Ok(categories);
            return await _context.Categories.ToListAsync();
        }

        #endregion



        #region GetUserById
        // GET: api/Category/{CategoriesID}
        [HttpGet("{CategoriesID}")]
        public async Task<ActionResult<Category>> GetUserById(int CategoriesID)
        {
            var category = await _context.Categories.FindAsync(CategoriesID);

            if (category == null)
                return NotFound();

            return Ok(category);
        }
        #endregion

        #region DeleteCategoryById
        // DELETE: api/Category/{CategoryID}
        [HttpDelete("{CategoryID}")]
        public async Task<IActionResult> DeleteCategoryById(int CategoryID)
        {
            var category = await _context.Categories.FindAsync(CategoryID);

            if (category == null)
                return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region InsertCategories
        // POST: api/Category
        [HttpPost]
        public async Task<IActionResult> InsertCategories(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserById), new { CategoriesID = category.CategoryId }, category);
        }

        #endregion

        #region UpdateCaegory
        // PUT: api/Category/{CategoriesID}
        [HttpPut("{CategoriesID}")]
        public async Task<IActionResult> UpdateUser(int CategoriesID, Category category)
        {
            if (CategoriesID != category.CategoryId)
                return BadRequest();

            var existingCategory = await _context.Categories.FindAsync(CategoriesID);
            if (existingCategory == null)
                return NotFound();

            existingCategory.CategoryName = category.CategoryName;
            existingCategory.IsActive = category.IsActive;
           
            existingCategory.UserId = category.UserId;
            existingCategory.Created = category.Created;
            existingCategory.Modified = category.Modified;
            if (!string.IsNullOrEmpty(category.ImageUrl))
            {
                existingCategory.ImageUrl = category.ImageUrl;
            }


            _context.Entry(existingCategory).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region CategoryTop10

        // GET: api/Category/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategoryTop10()
        {
            var topCategories = await _context.Categories
                .OrderByDescending(c => c.CategoryId)
                .Take(10)
                .ToListAsync();

            return Ok(topCategories);
        }

        #endregion


        #region Filter
        // GET: api/Category/filter?productName=Pizza&productId=5
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Category>>> Filter([FromQuery] string? productName, [FromQuery] decimal? Price, decimal? Quantity )
        {
            var query = _context.Categories
                .Include(c => c.Products)
                .AsQueryable();

            if (!string.IsNullOrEmpty(productName))
                query = query.Where(c => c.Products.Any(p => p.ProductName == productName));

            if (Price.HasValue)
                query = query.Where(c => c.Products.Any(p => p.Price == Price));

            if (Quantity.HasValue)
                query = query.Where(c => c.Products.Any(p => p.Quantity == Quantity));

            return await query.ToListAsync();
        }
        #endregion

        #region DropDown
        // GET: api/Category/dropdown
        [HttpGet("dropdown/User")]
        public async Task<ActionResult<IEnumerable<object>>> GetPackage()
        {
            return await _context.Users
                .Select(p => new { p.UserId, p.UserName })
                .ToListAsync();
        }
        #endregion
    }
}






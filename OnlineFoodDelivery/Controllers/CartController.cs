
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;

namespace NewOnlineShopping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        #region Configuration Fields
        private readonly OnlineFoodDeliveryContext _context;
        public CartController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAllCart
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cart>>> GetCategory()
        {
            var carts = await _context.Carts.ToListAsync();
            return Ok(carts);
        }
        #endregion

        #region GetCartById
        [HttpGet("{id}")]
        public async Task<ActionResult<Cart>> GetCartById(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }
            return Ok(cart);
        }
        #endregion

        #region DeleteCartById
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartById(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region InsertCart
        [HttpPost]
        public async Task<IActionResult> InsertCart(Cart cart)
        {
            cart.Created = DateTime.Now;
            cart.Modified = DateTime.Now;
            cart.TotalAmount = cart.Price * cart.Quantity;
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region UpdateCart
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCart(int id, Cart cart)
        {
            if (id != cart.CartId)
            {
                return BadRequest();
            }

            var existingCart = await _context.Carts.FindAsync(id);
            if (existingCart == null)
            {
                return NotFound();
            }

            existingCart.ProductId = cart.ProductId;
            existingCart.Quantity = cart.Quantity;
            existingCart.UserId = cart.UserId;
            existingCart.Price = cart.Price;
            existingCart.TotalAmount = cart.TotalAmount;
            existingCart.Modified = DateTime.Now;

            _context.Carts.Update(existingCart);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion
    }
}

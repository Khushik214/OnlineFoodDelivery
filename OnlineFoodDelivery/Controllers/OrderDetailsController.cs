 

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
         [Authorize]
    public class OrderDetailsController : ControllerBase
        {
            private readonly OnlineFoodDeliveryContext _context;

            public OrderDetailsController(OnlineFoodDeliveryContext context)
            {
                _context = context;
            }

        #region GetOrderDetails
        // GET: api/User
        [HttpGet]
            public async Task<ActionResult<IEnumerable<OrderDetails>>> GetUser()
            {
            var orderdetails = await _context.OrderDetails.Include(c => c.Product).
              Select(c => new
              {
                  c.OrderId,
                  c.Quantity,
                  c.ProductId,
                  ProductName = c.Product.ProductName, // Include User name
                  c.Amount,
                  c.TotalAmount,
                  c.Discount,
                  c.Created,
                  c.Modified
              })
              .ToListAsync();
            return Ok(orderdetails);
           
            }
        #endregion

        #region GetOrderDetailsById
        // GET: api/User/{UserID}
        [HttpGet("{OrderDetailsID}")]
            public async Task<ActionResult<Order>> GetOrderDetailsById(int OrderDetailsID)
            {
                var orderdetail = await _context.OrderDetails.FindAsync(OrderDetailsID);

                if (orderdetail == null)
                    return NotFound();

                return Ok(orderdetail);
            }
        #endregion

        #region DeleteOrderDetailsById
        // DELETE: api/User/{UserID}
        [HttpDelete("{OrderDetailsID}")]
            public async Task<IActionResult> DeleteOrderDetailsById(int OrderDetailsID)
            {
                var orderdetail = await _context.OrderDetails.FindAsync(OrderDetailsID);

                if (orderdetail == null)
                    return NotFound();

                _context.OrderDetails.Remove(orderdetail);
                await _context.SaveChangesAsync();

                return NoContent();
            }

        #endregion

        #region InsertOrderDetails
        // POST: api/User
        [HttpPost]
            public async Task<IActionResult> InsertOrderDetails(OrderDetails orderdetail)
            {
                await _context.OrderDetails.AddAsync(orderdetail);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetOrderDetailsById), new { OrderDetailsID = orderdetail.OrderDetailsId }, orderdetail);
            }
        #endregion

        // PUT: api/User/{UserID}
        //[HttpPut("{UserID}")]
        //public async Task<IActionResult> UpdateUser(int UserID, User user)
        //{
        //    if (UserID != user.UserId)
        //        return BadRequest();

        //    var existingUser = await _context.Users.FindAsync(UserID);
        //    if (existingUser == null)
        //        return NotFound();

        //    existingUser.UserName = user.UserName;
        //    existingUser.Email = user.Email;
        //    existingUser.Address = user.Address;
        //    existingUser.Moblie = user.Moblie;
        //    existingUser.Password = user.Password;
        //    existingUser.Role = user.Role;
        //    existingUser.UserTypeId = user.UserTypeId;
        //    existingUser.IsActive = user.IsActive;
        //    existingUser.Created = user.Created;
        //    existingUser.Modified = user.Modified;

        //    _context.Entry(existingUser).State = EntityState.Modified;
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        #region UpdateOrderDetails
        [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, OrderDetails orderDetails)
            {
                if (id != orderDetails.OrderDetailsId)
                    return BadRequest();

            orderDetails.Modified = DateTime.Now; // only set Modified timestamp

                _context.Entry(orderDetails).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await OrderDetailsExists(id))
                        return NotFound();

                    throw;
                }

                return NoContent();
            }

            private async Task<bool> OrderDetailsExists(int id)
            {
                return await _context.OrderDetails.AnyAsync(u => u.OrderDetailsId == id);
            }

        #endregion


        #region DropDown
        // GET: api/user/dropdown
        [HttpGet("dropdown/Product")]
        public async Task<ActionResult<IEnumerable<object>>> Getproducts()
        {
            return await _context.Products
                .Select(c => new { c.ProductId, c.ProductName })
                .ToListAsync();
        }
        #endregion

        #region OrderDetailsTop10
        // GET: api/OrderDetails/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<OrderDetails>>> GetOrderDetailsTop10()
        {
            var topOrderDetails = await _context.OrderDetails
                .OrderByDescending(c => c.OrderDetailsId)
                .Take(10)
                .ToListAsync();

            return Ok(topOrderDetails);
        }
        #endregion

    }
}






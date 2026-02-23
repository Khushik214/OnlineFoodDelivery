
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;


namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;

        public OrderController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }

        #region GetOrder
        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetUser()
        {
            var orders = await _context.Orders.Include(c => c.User).
               Select(c => new
               {
                   c.OrderId,
                   c.OrderNo,
                   c.OrderDate,
                   c.UserId,
                   UserName = c.User.UserName, // Include User name
                   c.Payments,
                   c.TotalAmount,
                   c.PaymentMode,
                   c.OrderStatus,
                   c.Created,
                   c.Modified
               })
               .ToListAsync();
            return Ok(orders);
           
        }

        #endregion

        //#region GetOrder
        //// GET: api/User
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Order>>> GetUser()
        //{
        //    //return await _context.Users.ToListAsync();
        //    // GET: api/StaffAPI


        //    var OrderList = await _context.Orders
        //        .Include(s => s.User)
        //        .Select(s => new
        //        {
        //            s.OrderId,
        //            s.OrderNo,
        //            s.OrderDate,
        //            s.PaymentMode,
        //            s.TotalAmount,
        //            s.OrderStatus,
        //            s.DeliveryDate,
        //            s.Created,
        //            s.Modified,
        //            s.UserId,
        //            UserName = s.User.UserName
        //        })
        //        .ToListAsync();

        //    return Ok(OrderList);
        //}
        //#endregion

        #region GetOrderById
        // GET: api/User/{UserID}
        [HttpGet("{OrderID}")]
        public async Task<ActionResult<Order>> GetOrderById(int OrderID)
        {
            var order = await _context.Orders.FindAsync(OrderID);

            if (order == null)
                return NotFound();

            return Ok(order);
        }
        #endregion

        #region DeleteOrderById
        // DELETE: api/User/{UserID}
        [HttpDelete("{OrderID}")]
        public async Task<IActionResult> DeleteOrderById(int OrderID)
        {
            var order = await _context.Orders.FindAsync(OrderID);

            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region Delete Multiple Orders
        // DELETE: api/Order/DeleteMultiple
        // API ma
        [HttpPost("DeleteMultiple")]
        public async Task<IActionResult> DeleteMultipleOrders([FromBody] List<int> orderIds)
        {
            if (orderIds == null || !orderIds.Any())
                return BadRequest("No order IDs provided.");

            var orders = _context.Orders.Where(o => orderIds.Contains(o.OrderId)).ToList();

            if (!orders.Any())
                return NotFound("No matching orders found.");

            _context.Orders.RemoveRange(orders);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Orders deleted successfully" });
        }

        #endregion



        #region InsertOrder
        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> InsertOrder(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrderById), new { OrderID = order.OrderId }, order);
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

        #region UpdateOrder
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Order order)
        {
            if (id != order.OrderId)
                return BadRequest();

            order.Modified = DateTime.Now; // only set Modified timestamp

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await OrderExists(id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        private async Task<bool> OrderExists(int id)
        {
            return await _context.Orders.AnyAsync(u => u.OrderId == id);
        }

        #endregion

        #region DreopDown
        // GET: api/user/dropdown
        [HttpGet("dropdown/User")]
        public async Task<ActionResult<IEnumerable<object>>> GetUsers()
        {
            return await _context.Users
                .Select(c => new { c.UserId, c.UserName })
                .ToListAsync();
        }
        #endregion

        #region OrderTop10

        // GET: api/Order/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrderTop10()
        {
            var topOrders = await _context.Orders
                .OrderByDescending(c => c.OrderId)
                .Take(10)
                .ToListAsync();

            return Ok(topOrders);
        }
        #endregion
    }
}



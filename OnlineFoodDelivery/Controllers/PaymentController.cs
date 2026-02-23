using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;

        public PaymentController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }

        #region GetPayment

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPayment()
        {
            return await _context.Payments.ToListAsync();
        }
        #endregion

        #region PaymentById
        // GET: api/Product/{ProductsID}
        [HttpGet("{PaymentID}")]
        public async Task<ActionResult<Payment>> GetPaymentById(int PaymentID)
        {
            var payment = await _context.Payments.FindAsync(PaymentID);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }
        #endregion

        #region DeleteById
        // DELETE: api/Product/{ProductsID}
        [HttpDelete("{PaymentID}")]
        public async Task<IActionResult> DeletePaymentById(int PaymentID)
        {
            var payment = await _context.Payments.FindAsync(PaymentID);

            if (payment == null)
                return NotFound();

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion

        #region InsertPayment
        // POST: api/Product
        [HttpPost]
        public async Task<IActionResult> InsertPayment([FromBody] Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPaymentById), new { PaymentID = payment.PaymentId }, payment);
        }
        #endregion

        #region UpdatePayment
        // PUT: api/Product/{ProductID}
        [HttpPut("{PaymentID}")]
        public async Task<IActionResult> UpdatePayment(int PaymentID, [FromBody] Payment payment)
        {
            if (PaymentID != payment.PaymentId)
                return BadRequest("ProductID does not match.");

            var existingPayment = await _context.Payments.FindAsync(PaymentID);
            if (existingPayment == null)
                return NotFound();

            // Update fields
            existingPayment.PaymentModeId = payment.PaymentModeId;
            existingPayment.TotalPayment = payment.TotalPayment;
            existingPayment.PaymentStatus = payment.PaymentStatus;
            existingPayment.OrderId = payment.OrderId;
            existingPayment.UserId = payment.UserId;
            existingPayment.Created = payment.Created;
            existingPayment.Modified = payment.Modified;

            _context.Payments.Update(existingPayment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion


        #region PaymentTop10
        // GET: api/Product/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPaymentTop10()
        {
            var topPayment = await _context.Payments
                .OrderByDescending(p => p.PaymentId)
                .Take(10)
                .ToListAsync();

            return Ok(topPayment);
        }
        #endregion



        #region Filter
        //// GET: api/Product/filter?categoryName=Pizza&categoryId=2
        //[HttpGet("filter")]
        //public async Task<ActionResult<IEnumerable<Payment>>> Filter([FromQuery] string? categoryName)
        //{
        //    var query = _context.Payments.Include(p => p.Category).AsQueryable();

        //    if (!string.IsNullOrEmpty(categoryName))
        //        query = query.Where(p => p.Category.CategoryName == categoryName);

        //    //if (categoryId.HasValue)
        //    //    query = query.Where(p => p.CategoryId == categoryId);

        //    return await query.ToListAsync();
        //}
        #endregion

        #region DropDown

        // GET: api/Category/dropdown
        [HttpGet("dropdown/PaymentMode")]
        public async Task<ActionResult<IEnumerable<object>>> GetPaymentMode()
        {
            return await _context.PaymentModes
                .Select(c => new { c.PaymentModeId, c.PaymentModeName })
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




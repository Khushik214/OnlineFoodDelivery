using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentModeController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;

        public PaymentModeController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }

        #region GetPaymentMode
        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentMode>>> GetPaymentMode()
        {
            return await _context.PaymentModes.ToListAsync();
        }
        #endregion


        #region GetPaymentModeById
        // GET: api/Product/{ProductsID}
        [HttpGet("{PaymentModeID}")]
        public async Task<ActionResult<PaymentMode>> GetPaymentModeById(int PaymentModeID)
        {
            var paymentmode = await _context.PaymentModes.FindAsync(PaymentModeID);

            if (paymentmode == null)
                return NotFound();

            return Ok(paymentmode);
        }
        #endregion

        #region DeleteById
        // DELETE: api/Product/{ProductsID}
        [HttpDelete("{PaymentModeID}")]
        public async Task<IActionResult> DeletePaymentById(int PaymentModeID)
        {
            var paymentmode = await _context.PaymentModes.FindAsync(PaymentModeID);

            if (paymentmode == null)
                return NotFound();

            _context.PaymentModes.Remove(paymentmode);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region InsertPaymentMode
        // POST: api/Product
        [HttpPost]
        public async Task<IActionResult> InsertPaymentMode([FromBody] PaymentMode paymentmode)
        {
            await _context.PaymentModes.AddAsync(paymentmode);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPaymentModeById), new { PaymentModeID = paymentmode.PaymentModeId }, paymentmode);
        }
        #endregion

        #region UpdatePaymentMode
        // PUT: api/Product/{ProductID}
        [HttpPut("{PaymentModeID}")]
        public async Task<IActionResult> UpdatePaymentMode(int PaymentModeID, [FromBody] PaymentMode paymentmode)
        {
            if (PaymentModeID != paymentmode.PaymentModeId)
                return BadRequest("PaymentModeID does not match.");

            var existingPaymentMode = await _context.PaymentModes.FindAsync(PaymentModeID);
            if (existingPaymentMode == null)
                return NotFound();

            // Update fields
          
            existingPaymentMode.PaymentModeName = paymentmode.PaymentModeName;
            existingPaymentMode.Created = paymentmode.Created;
            existingPaymentMode.Modified = paymentmode.Modified;

            _context.PaymentModes.Update(existingPaymentMode);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion


        #region PaymentModeTop10
        // GET: api/Product/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<PaymentMode>>> GetPaymentModeTop10()
        {
            var topPaymentMode = await _context.PaymentModes
                .OrderByDescending(p => p.PaymentModeId)
                .Take(10)
                .ToListAsync();

            return Ok(topPaymentMode);
        }
        #endregion



    }
}




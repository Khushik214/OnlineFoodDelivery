
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OnlineFoodDelivery.Models;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    

    public class UserController : ControllerBase
    {
        private readonly OnlineFoodDeliveryContext _context;
        private readonly IConfiguration _configuration;
        private readonly IValidator<User> _validator;


        #region Configuration fields
        public UserController(OnlineFoodDeliveryContext context, IValidator<User> validator,IConfiguration configuration)
        {
            _context = context;
            _validator = validator;
            _configuration = configuration;
        }
        #endregion

        #region GetUser
        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUser()
        {
            //return await _context.Users.ToListAsync();
            // GET: api/StaffAPI
            
           
                var UserList = await _context.Users
                    .Include(s => s.UserType)
                    .Select(s => new
                    {
                        s.UserId,
                        s.UserName,
                        s.Email,
                        s.Address,
                        s.Mobile,
                        s.Password,
                        s.Role,
                        s.IsActive,
                        s.Created,
                        s.Modified,
                        s.UserTypeId,
                        UserTypeName = s.UserType.UserTypeName
                    })
                    .ToListAsync();

                return Ok(UserList);
            }
        #endregion

        #region GetUserById
        // GET: api/User/{UserID}
        [HttpGet("{UserID}")]
        public async Task<ActionResult<User>> GetUserById(int UserID)
        {
            var user = await _context.Users.FindAsync(UserID);

            if (user == null)
                return NotFound();

            return Ok(user);
        }
        #endregion


        #region DeleteById
        // DELETE: api/User/{UserID}
        [HttpDelete("{UserID}")]
        public async Task<IActionResult> DeleteUserById(int UserID)
        {
            var user = await _context.Users.FindAsync(UserID);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion


        #region CreateUser
        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> InsertUser([FromBody]User user)
        {


            var validationResult = await _validator.ValidateAsync(user);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new
                {
                    Property = e.PropertyName,
                    Error = e.ErrorMessage
                }));
            }

            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetUserById), new { UserID = user.UserId }, user);
            }
            catch(Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
           
        }
        #endregion


        #region UpdateUser
        // Put: api/User
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            if (id != user.UserId)
                return BadRequest();

            user.Modified = DateTime.Now; // only set Modified timestamp

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await UserExists(id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        

        private async Task<bool> UserExists(int id)
        {
            return await _context.Users.AnyAsync(u => u.UserId == id);
        }
        #endregion

        #region UserTypeDropDown

        [HttpGet("dropdown/UserTypes")]
        public async Task<ActionResult<IEnumerable<object>>> UserTypeDropDown()
        {
            return await _context.UserTypes
                .Select(c => new { c.UserTypeId, c.UserTypeName })
                .ToListAsync();
        }
        #endregion

        #region Login
        

        [AllowAnonymous]
        // 🔑 Generate Token with Role & Expiry from appsettings.json
        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
         new Claim(ClaimTypes.Name, user.UserName),
         new Claim("UserID", user.UserId.ToString()),
         new Claim(ClaimTypes.Role, user.UserType.UserTypeName)
     };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous]
        // ✅ LOGIN API
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUser loginUser)

        {
            var user = await _context.Users
         .Include(u => u.UserType)
         .FirstOrDefaultAsync(u =>
             (
                 u.UserName == loginUser.UserName ||   // Username match
                 u.Email == loginUser.UserName ||      // Email match
                 u.Mobile == loginUser.UserName         // Phone match
             )
             && u.Password == loginUser.Password
             && u.UserType.UserTypeName == loginUser.UserTypeName
         );

            if (user == null)
                return Unauthorized(new { message = "Invalid username, email, phone, or password" });

            if (user.UserType == null)
            {
                return StatusCode(500, new { message = "User Type not assigned" });
            }

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new { user.UserId, user.UserName, user.Email, user.Mobile, user.UserType }
            });
        }

        #endregion

        #region Register
        // POST: api/User/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // check if email already exists
            if (_context.Users.Any(u => u.Email == model.Email))
            {
                return BadRequest(new { message = "Email already exists" });
            }

            model.Created = DateTime.Now;
            model.Modified = DateTime.Now;

            _context.Users.Add(model);
            _context.SaveChanges();

            return Ok(new { message = "User registered successfully", model });
        }
        #endregion

        #region Usertop10
        // GET: api/User/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<User>>> GetUserTop10()
        {
            var topUser = await _context.Users
                .OrderByDescending(p => p.UserId)
                .Take(10)
                .ToListAsync();

            return Ok(topUser);
        }
        #endregion


        #region FilterOnUser
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<User>>> Filter([FromQuery] string? UserName, [FromQuery] string? Role, [FromQuery] string? Email)
        {
            var query = _context.Users.AsQueryable(); // badha int para lakhvana
                                                         //Include means User table ma jetla record 6 aene mare Package sathe map krva 6

            if (!string.IsNullOrWhiteSpace(UserName))
            {
                query = query.Where(p => p.UserName.Contains(UserName));
            }
            if (!string.IsNullOrWhiteSpace(Role))
            {
                query = query.Where(p => p.Role.Contains(Role));
            }
            if (!string.IsNullOrWhiteSpace(Email))
            {
                query = query.Where(p => p.Email.Contains(Email));
            }
            return await query.ToListAsync();
        }
        #endregion

        #region AdminStats
        [HttpGet("admin/stats")]
        public IActionResult GetAdminStats()
        {
            var stats = new
            {
                UserCount = _context.Users.Count(),
                UserTypesCount = _context.UserTypes.Count(),
                ProductsCount = _context.Products.Count(),
                OrdersCount = _context.Orders.Count(),
                OrderDetailsCount = _context.OrderDetails.Count(),
                PaymentsCount = _context.Payments.Count(),
                PaymentModesCount = _context.PaymentModes.Count(),
                CategoriesCount = _context.Categories.Count(),
                CartsCount = _context.Carts.Count()
            };

            return Ok(stats);
        }
        #endregion

    }
}



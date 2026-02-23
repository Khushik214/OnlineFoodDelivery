using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineFoodDelivery.Models;
using Microsoft.AspNetCore.Authorization;

namespace OnlineFoodDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTypeController : ControllerBase
    {
        #region Configuration Fields 
        private readonly OnlineFoodDeliveryContext _context;

        public UserTypeController(OnlineFoodDeliveryContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAllUserType       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserType>>> GetUserType()
        {
            var userTypes = await _context.UserTypes.ToListAsync();
            return Ok(userTypes);
        }
        #endregion

        #region GetUserTypeById        
        [HttpGet("{UserTypeID}")]
        public async Task<ActionResult<UserType>> GetUserTypeById(int UserTypeID)
        {
            var userType = await _context.UserTypes.FindAsync(UserTypeID);
            if (userType == null)
                return NotFound();

            return Ok(userType);
        }
        #endregion

        #region DeleteUserTypeById        
        [HttpDelete("{UserTypeID}")]
        public async Task<IActionResult> DeleteUserTypeById(int UserTypeID)
        {
            var userType = await _context.UserTypes.FindAsync(UserTypeID);
            if (userType == null)
                return NotFound();

            _context.UserTypes.Remove(userType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region InsertUserType 
        [HttpPost]
        public async Task<IActionResult> InsertUserType(UserType userType)
        {
            await _context.UserTypes.AddAsync(userType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserTypeById), new { UserTypeID = userType.UserTypeId }, userType);
        }
        #endregion

        #region UpdateUserType         
        [HttpPut("{UserTypeID}")]
        public async Task<IActionResult> UpdateUserType(int UserTypeID, UserType userType)
        {
            if (UserTypeID != userType.UserTypeId)
                return BadRequest("UserTypeID does not match.");

            var existingUserType = await _context.UserTypes.FindAsync(UserTypeID);
            if (existingUserType == null)
                return NotFound();

            existingUserType.UserTypeName = userType.UserTypeName;
            existingUserType.Created = userType.Created;
            existingUserType.Modified = userType.Modified;

            _context.UserTypes.Update(existingUserType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion

        #region UserTypeTop10
        // GET: api/UserType/top10
        [HttpGet("top10")]
        public async Task<ActionResult<IEnumerable<UserType>>> GetUserTypeTop10()
        {
            var topUserType = await _context.UserTypes
                .OrderByDescending(p => p.UserTypeId)
                .Take(10)
                .ToListAsync();

            return Ok(topUserType);
        }
        #endregion

        #region Filter(Search)
        //// In UserTypeController.cs (API Project)
        //[HttpGet("filter")]
        //public async Task<IActionResult> FilterUserTypes(string? name, DateTime? createdAfter, DateTime? createdBefore)
        //{
        //    var query = _context.UserTypes.AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(name))
        //        query = query.Where(u => u.UserTypeName.Contains(name));

        //    if (createdAfter.HasValue)
        //        query = query.Where(u => u.Created >= createdAfter.Value);

        //    if (createdBefore.HasValue)
        //        query = query.Where(u => u.Created <= createdBefore.Value);

        //    var result = await query.ToListAsync();
        //    return Ok(result);
        //}

        [HttpGet("filter")]
        public async Task<IActionResult> FilterUserTypes(
    string? name,
    DateTime? createdAfter,
    DateTime? createdBefore,
    int pageNumber = 1,
    int pageSize = 5)
        {
            var query = _context.UserTypes.AsQueryable();

            // Apply filters dynamically
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(u => u.UserTypeName.Contains(name));

            if (createdAfter.HasValue)
                query = query.Where(u => u.Created >= createdAfter.Value);

            if (createdBefore.HasValue)
                query = query.Where(u => u.Created <= createdBefore.Value);


            // Get total records for pagination
            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            // Fetch paginated data
            var userTypes = await query
                .OrderBy(u => u.UserTypeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                TotalRecords = totalRecords,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                UserTypes = userTypes
            });
        }

        #endregion
    }
}

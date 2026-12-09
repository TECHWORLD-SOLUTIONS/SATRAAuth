using MailKit.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Models;
using SATRAAuth.Services.Audit;
using SATRAAuth.Services.Email;
using SATRAAuth.Services.User;
using System.Drawing.Printing;
using System.Security.Claims;
using System.Security.Cryptography;
using static SATRAAuth.Services.User.UserDtos;

namespace SATRAAuth.Controllers
{

    [ApiController]
    [Route("api/users")]
    [Authorize]


    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IUserService _user;
        public UserController(AppDbContext db, IUserService user)
        {
            _db = db;
            _user = user;
        }


        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAll(string? Username, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20)
        {
            var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var adminEmail = User.FindFirstValue(ClaimTypes.Email)!;

            var pagedResult = await _user.GetAllAsync(Username, pageIndex, pageSize, adminId, adminEmail);
            if (!pagedResult.Items.Any())
                return Ok(ApiResponse<PagedResult<UserResultDto>>.ReturnResult("No result", pagedResult, 200));

            return Ok(ApiResponse<PagedResult<UserResultDto>>.ReturnResult("Get list user success", pagedResult, 200));
        }


        [HttpPost("{id:Guid}/reset-password")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ResetPassword(Guid id)
        {
            var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var adminEmail = User.FindFirstValue(ClaimTypes.Email)!;

            var result = await _user.ResetPassword(id, adminId, adminEmail);
            return Ok(ApiResponse<string>.ReturnResult("Reset user success", result, 200));
        }

        //[HttpPost("me")]
        //[Authorize]
        //public async Task<IActionResult> Me()
        //{
        //    var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    if (string.IsNullOrEmpty(idClaim))
        //        return Unauthorized();

        //    var id = Guid.Parse(idClaim);

        //    var result = await _user.Me(id);

        //    if (result == null)
        //        return NotFound(new { message = "Không tìm thấy user" });

        //    return Ok(result);
        //}
    } 
}



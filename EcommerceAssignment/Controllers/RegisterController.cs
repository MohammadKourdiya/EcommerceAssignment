using EcommerceApi.DTOs;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
       
        private readonly UserManager<User> _userManager;
        public AccountController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

       
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
           
            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName
            };

           
            var result = await _userManager.CreateAsync(user, model.Password);

           
            if (result.Succeeded)
            {
                return Ok(new { message = $"تم تسجيل الحساب بنجاح! أهلاً بك يا {model.FirstName}" });
            }

            return BadRequest(result.Errors);
        }
    }
}
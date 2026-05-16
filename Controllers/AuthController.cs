using Microsoft.AspNetCore.Mvc;
using InventoryApi.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using InventoryApi;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static List<User> _users = new()
        {
            new User { Id = 1, Username = "admin", Password = "123", Role = "Admin" },
            new User { Id = 2, Username = "staff", Password = "123", Role = "Staff" }
        };

        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username == login.Username &&
                u.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid username or password");

            return Ok(new { message = "Login successful", role = user.Role });
        }
    }
}
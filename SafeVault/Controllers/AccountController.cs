using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using System.Data;
using System.Security.Claims;

namespace SafeVault.Controllers
{
    public class AccountController(IDbConnection dbConnection) : Controller
    {
        private readonly IDbConnection _dbConnection = dbConnection;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _dbConnection.QuerySingleOrDefaultAsync<User>("SELECT * FROM Users WHERE UserName LIKE @UserName", new { UserName = username });
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("UserId", user.UserID.ToString())
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Invalid credentials");
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();

        [Authorize]
        public IActionResult Profile()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
            if (userIdClaim == null)
            {
                return RedirectToAction("Logout");
            }

            var userId = int.Parse(userIdClaim.Value);
            var user = _dbConnection.QuerySingleOrDefault<User>("SELECT * FROM Users WHERE UserID = @UserID", new { UserID = userId });
            if (user == null)
            {
                return RedirectToAction("Logout");
            }

            return View(user);
        }
    }
}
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

        [HttpGet]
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Profile([Bind("UserID,UserName,Email,Password,Role")] User user)
        {
            var currentUserIdClaim = User.FindFirst("UserId");
            var currentUserId = currentUserIdClaim is not null ? int.Parse(currentUserIdClaim.Value) : (int?)null;
            if (user.UserID != currentUserId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _dbConnection.QuerySingleAsync<User>("SELECT * FROM Users WHERE UserID = @UserID", new { UserID = user.UserID });

                    existingUser.UserName = user.UserName.Trim();
                    existingUser.Email = user.Email;
                    existingUser.PasswordHash = string.IsNullOrEmpty(user.Password) ? existingUser.PasswordHash : BCrypt.Net.BCrypt.HashPassword(user.Password);
                    existingUser.Role = user.Role;
                    
                    await _dbConnection.ExecuteAsync("UPDATE Users SET UserName = @UserName, Email = @Email, PasswordHash = @PasswordHash WHERE UserID = @UserID", existingUser);
                    return RedirectToAction(nameof(Profile));
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            return View(user);
        }
    }
}
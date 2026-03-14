using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using Dapper;
using System.Data;
using Microsoft.AspNetCore.Authorization;

namespace SafeVault.Controllers;

public class UsersController(IDbConnection dbConnection) : Controller
{
    // GET: Users
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var users = await dbConnection.QueryAsync<User>("SELECT * FROM Users");
        return View(users);
    }

    // GET: Users/Details/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var currentUserIdClaim = User.FindFirst("UserId");
        var currentUserId = currentUserIdClaim is not null ? int.Parse(currentUserIdClaim.Value) : (int?)null;
        if (id != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var user = await dbConnection.QuerySingleAsync<User>("SELECT * FROM Users WHERE UserID = @Id", new { Id = id });
        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    // GET: Users/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("UserName,Email,Password,Role")] User user)
    {
        if (ModelState.IsValid)
        {
            user.UserName = user.UserName.Trim();
            user.PasswordHash = string.IsNullOrEmpty(user.Password) ? BCrypt.Net.BCrypt.GenerateSalt() : BCrypt.Net.BCrypt.EnhancedHashPassword(user.Password);
            await dbConnection.ExecuteAsync("INSERT INTO Users (UserName, Email, PasswordHash, Role) VALUES (@UserName, @Email, @PasswordHash, @Role)", user);
            
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    // GET: Users/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var currentUserIdClaim = User.FindFirst("UserId");
        var currentUserId = currentUserIdClaim is not null ? int.Parse(currentUserIdClaim.Value) : (int?)null;
        if (id != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var user = await dbConnection.QuerySingleAsync<User>("SELECT * FROM Users WHERE UserID = @Id", new { Id = id });
        if (user == null)
        {
            return NotFound();
        }
        
        return View(user);
    }

    // POST: Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("UserID,UserName,Email,Password,Role")] User user)
    {
        if (id != user.UserID)
        {
            return NotFound();
        }

        var currentUserIdClaim = User.FindFirst("UserId");
        var currentUserId = currentUserIdClaim is not null ? int.Parse(currentUserIdClaim.Value) : (int?)null;
        if (id != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var existingUser = await dbConnection.QuerySingleAsync<User>("SELECT * FROM Users WHERE UserID = @UserID", new { user.UserID });

                existingUser.UserName = user.UserName.Trim();
                existingUser.Email = user.Email;
                existingUser.PasswordHash = string.IsNullOrEmpty(user.Password) ? existingUser.PasswordHash : BCrypt.Net.BCrypt.EnhancedHashPassword(user.Password);
                existingUser.Role = user.Role;

                await dbConnection.ExecuteAsync("UPDATE Users SET UserName = @UserName, Email = @Email, PasswordHash = @PasswordHash, Role = @Role WHERE UserID = @UserID", existingUser);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
        return View(user);
    }

    // GET: Users/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await dbConnection.QuerySingleAsync<User>("SELECT * FROM Users WHERE UserID = @Id", new { Id = id });
        if (user == null)
        {
            return NotFound();
        }

        await dbConnection.ExecuteAsync("DELETE FROM Users WHERE UserID = @Id", new { Id = id });

        return RedirectToAction(nameof(Index));
    }
}
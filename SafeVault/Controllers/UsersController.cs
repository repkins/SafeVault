using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using Dapper;
using System.Data;

namespace SafeVault.Controllers;

public class UsersController(IDbConnection dbConnection) : Controller
{
    // GET: Users
    public async Task<IActionResult> Index()
    {
        var users = await dbConnection.QueryAsync<User>("SELECT * FROM Users");
        return View(users);
    }

    // GET: Users/Details/5
    public async Task<IActionResult> Details(int? id)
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

        return View(user);
    }

    // GET: Users/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("UserName,Email")] User user)
    {
        if (ModelState.IsValid)
        {
            user.UserName = user.UserName.Trim();
            await dbConnection.ExecuteAsync("INSERT INTO Users (UserName, Email) VALUES (@UserName, @Email)", user);
            
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    // GET: Users/Edit/5
    public async Task<IActionResult> Edit(int? id)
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
        return View(user);
    }

    // POST: Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("UserID,UserName,Email")] User user)
    {
        if (id != user.UserID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                user.UserName = user.UserName.Trim();
                await dbConnection.ExecuteAsync("UPDATE Users SET UserName = @UserName, Email = @Email WHERE UserID = @UserID", user);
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
using System.Security.Claims;
using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BookStore.Controllers;

/// <summary>
/// Quản lý người dùng – chỉ Admin.
/// </summary>
[Authorize(Roles = Roles.Admin)]
public class UsersController : Controller
{
    private readonly MongoDbContext _db;

    public UsersController(MongoDbContext db) => _db = db;

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET: /Users
    public async Task<IActionResult> Index()
    {
        var users = await _db.Users.Find(_ => true)
            .SortBy(u => u.Role).ThenBy(u => u.Username)
            .ToListAsync();
        ViewBag.CurrentUserId = CurrentUserId;
        return View(users);
    }

    // POST: /Users/ChangeRole/{id}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        if (!ObjectId.TryParse(id, out _) || !Roles.All.Contains(role)) return BadRequest();

        if (id == CurrentUserId)
        {
            TempData["Error"] = "Không thể tự đổi quyền của chính mình.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.Find(u => u.Id == id).FirstOrDefaultAsync();
        if (user == null) return NotFound();

        if (user.Role == Roles.Admin && role != Roles.Admin && await CountAdminsAsync() <= 1)
        {
            TempData["Error"] = "Phải còn ít nhất một Admin.";
            return RedirectToAction(nameof(Index));
        }

        await _db.Users.UpdateOneAsync(u => u.Id == id, Builders<AppUser>.Update.Set(u => u.Role, role));
        TempData["Message"] = $"Đã đổi quyền của {user.Username} thành {role}.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/Delete/{id}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return BadRequest();

        if (id == CurrentUserId)
        {
            TempData["Error"] = "Không thể tự xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.Find(u => u.Id == id).FirstOrDefaultAsync();
        if (user == null) return NotFound();

        if (user.Role == Roles.Admin && await CountAdminsAsync() <= 1)
        {
            TempData["Error"] = "Phải còn ít nhất một Admin.";
            return RedirectToAction(nameof(Index));
        }

        await _db.Users.DeleteOneAsync(u => u.Id == id);
        TempData["Message"] = $"Đã xóa tài khoản {user.Username}.";
        return RedirectToAction(nameof(Index));
    }

    private Task<long> CountAdminsAsync() => _db.Users.CountDocumentsAsync(u => u.Role == Roles.Admin);
}

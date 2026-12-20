using System.Security.Claims;
using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace BookStore.Controllers;

public class AccountController : Controller
{
    private readonly MongoDbContext _db;
    private readonly IPasswordHasher<AppUser> _hasher;

    public AccountController(MongoDbContext db, IPasswordHasher<AppUser> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    // GET: /Account/Login
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Books");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST: /Account/Login
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var username = model.Username.Trim().ToLowerInvariant();
        var user = await _db.Users.Find(u => u.Username == username).FirstOrDefaultAsync();

        var result = user == null
            ? PasswordVerificationResult.Failed
            : _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            // Không nói rõ sai tên hay sai mật khẩu, để tránh dò tên tài khoản
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View(model);
        }

        // Thuật toán băm đã được nâng cấp → băm lại mật khẩu theo chuẩn mới
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user!.PasswordHash = _hasher.HashPassword(user, model.Password);
            await _db.Users.UpdateOneAsync(u => u.Id == user.Id,
                Builders<AppUser>.Update.Set(u => u.PasswordHash, user.PasswordHash));
        }

        await SignInAsync(user!, model.RememberMe);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);
        return RedirectToAction("Index", "Books");
    }

    // GET: /Account/Register
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Books");
        return View(new RegisterViewModel());
    }

    // POST: /Account/Register
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var username = model.Username.Trim().ToLowerInvariant();
        var email = model.Email.Trim().ToLowerInvariant();

        if (await _db.Users.CountDocumentsAsync(u => u.Username == username) > 0)
            ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập đã được sử dụng.");
        if (await _db.Users.CountDocumentsAsync(u => u.Email == email) > 0)
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
        if (!ModelState.IsValid) return View(model);

        // Tài khoản tự đăng ký luôn là User; chỉ Admin mới cấp quyền Admin
        var user = new AppUser { Username = username, Email = email, Role = Roles.User };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);

        try
        {
            await _db.Users.InsertOneAsync(user);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            // Trường hợp 2 người đăng ký cùng lúc cùng tên/email (unique index chặn lại)
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc email đã được sử dụng.");
            return View(model);
        }

        await SignInAsync(user, isPersistent: false);
        TempData["Message"] = $"Đăng ký thành công. Xin chào {user.Username}!";
        return RedirectToAction("Index", "Books");
    }

    // POST: /Account/Logout
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // GET: /Account/AccessDenied
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private async Task SignInAsync(AppUser user, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id!),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = isPersistent });
    }
}

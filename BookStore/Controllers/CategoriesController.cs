using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BookStore.Controllers;

public class CategoriesController : Controller
{
    private readonly MongoDbContext _db;

    public CategoriesController(MongoDbContext db) => _db = db;

    // GET: /Categories
    public async Task<IActionResult> Index()
    {
        var list = await _db.Categories.Find(_ => true).SortBy(c => c.Name).ToListAsync();
        return View(list);
    }

    // GET: /Categories/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        var item = await FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    // GET: /Categories/Create
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create() => View(new Category());

    // POST: /Categories/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(Category model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Id = null; // để MongoDB tự sinh ObjectId
        await _db.Categories.InsertOneAsync(model);
        TempData["Message"] = "Đã thêm thể loại.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Categories/Edit/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    // POST: /Categories/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id, Category model)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();
        if (!ModelState.IsValid) return View(model);

        model.Id = id;
        var result = await _db.Categories.ReplaceOneAsync(c => c.Id == id, model);
        if (result.MatchedCount == 0) return NotFound();

        TempData["Message"] = "Đã cập nhật thể loại.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Categories/Delete/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await FindAsync(id);
        if (item == null) return NotFound();

        ViewBag.BookCount = await _db.Books.CountDocumentsAsync(b => b.CategoryId == id);
        return View(item);
    }

    // POST: /Categories/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        // Không cho xóa thể loại đang được sách tham chiếu
        if (await _db.Books.CountDocumentsAsync(b => b.CategoryId == id) > 0)
        {
            TempData["Error"] = "Không thể xóa: vẫn còn sách thuộc thể loại này.";
            return RedirectToAction(nameof(Index));
        }

        await _db.Categories.DeleteOneAsync(c => c.Id == id);
        TempData["Message"] = "Đã xóa thể loại.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Category?> FindAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await _db.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();
    }
}

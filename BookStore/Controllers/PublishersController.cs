using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BookStore.Controllers;

public class PublishersController : Controller
{
    private readonly MongoDbContext _db;

    public PublishersController(MongoDbContext db) => _db = db;

    // GET: /Publishers
    public async Task<IActionResult> Index()
    {
        var list = await _db.Publishers.Find(_ => true).SortBy(p => p.Name).ToListAsync();
        return View(list);
    }

    // GET: /Publishers/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        var item = await FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    // GET: /Publishers/Create
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create() => View(new Publisher());

    // POST: /Publishers/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(Publisher model)
    {
        if (!ModelState.IsValid) return View(model);

        model.Id = null;
        await _db.Publishers.InsertOneAsync(model);
        TempData["Message"] = "Đã thêm nhà xuất bản.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Publishers/Edit/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    // POST: /Publishers/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id, Publisher model)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();
        if (!ModelState.IsValid) return View(model);

        model.Id = id;
        var result = await _db.Publishers.ReplaceOneAsync(p => p.Id == id, model);
        if (result.MatchedCount == 0) return NotFound();

        TempData["Message"] = "Đã cập nhật nhà xuất bản.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Publishers/Delete/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await FindAsync(id);
        if (item == null) return NotFound();

        ViewBag.BookCount = await _db.Books.CountDocumentsAsync(b => b.PublisherId == id);
        return View(item);
    }

    // POST: /Publishers/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        // Không cho xóa NXB đang được sách tham chiếu
        if (await _db.Books.CountDocumentsAsync(b => b.PublisherId == id) > 0)
        {
            TempData["Error"] = "Không thể xóa: vẫn còn sách của nhà xuất bản này.";
            return RedirectToAction(nameof(Index));
        }

        await _db.Publishers.DeleteOneAsync(p => p.Id == id);
        TempData["Message"] = "Đã xóa nhà xuất bản.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Publisher?> FindAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await _db.Publishers.Find(p => p.Id == id).FirstOrDefaultAsync();
    }
}

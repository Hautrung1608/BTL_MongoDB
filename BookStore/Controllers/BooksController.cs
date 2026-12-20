using System.Text.RegularExpressions;
using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BookStore.Controllers;

public class BooksController : Controller
{
    private readonly MongoDbContext _db;

    public BooksController(MongoDbContext db) => _db = db;

    // GET: /Books  hoặc  /Books?title=...&minPrice=...&maxPrice=...
    // Không truyền tham số => hiển thị toàn bộ sách.
    public async Task<IActionResult> Index(string? title, decimal? minPrice, decimal? maxPrice)
    {
        var fb = Builders<Book>.Filter;
        var filter = fb.Empty;

        // Tìm theo tiêu đề: chứa chuỗi, không phân biệt hoa thường
        if (!string.IsNullOrWhiteSpace(title))
        {
            var pattern = Regex.Escape(title.Trim());
            filter &= fb.Regex(b => b.Title, new BsonRegularExpression(pattern, "i"));
        }

        // Tìm theo khoảng giá
        if (minPrice.HasValue) filter &= fb.Gte(b => b.Price, minPrice.Value);
        if (maxPrice.HasValue) filter &= fb.Lte(b => b.Price, maxPrice.Value);

        var books = await _db.Books.Find(filter).SortBy(b => b.Title).ToListAsync();

        // Lấy tên thể loại / NXB để hiển thị thay cho id
        var categories = (await _db.Categories.Find(_ => true).ToListAsync())
            .ToDictionary(c => c.Id!, c => c.Name);
        var publishers = (await _db.Publishers.Find(_ => true).ToListAsync())
            .ToDictionary(p => p.Id!, p => p.Name);

        var vm = new BookListViewModel
        {
            Title = title,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Books = books.Select(b => new BookRow
            {
                Book = b,
                CategoryName = b.CategoryId != null && categories.TryGetValue(b.CategoryId, out var cn) ? cn : "(không rõ)",
                PublisherName = b.PublisherId != null && publishers.TryGetValue(b.PublisherId, out var pn) ? pn : "(không rõ)"
            }).ToList()
        };
        return View(vm);
    }

    // GET: /Books/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        var book = await FindAsync(id);
        if (book == null) return NotFound();

        ViewBag.CategoryName = (await _db.Categories.Find(c => c.Id == book.CategoryId).FirstOrDefaultAsync())?.Name;
        ViewBag.PublisherName = (await _db.Publishers.Find(p => p.Id == book.PublisherId).FirstOrDefaultAsync())?.Name;
        return View(book);
    }

    // GET: /Books/Create
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View(new Book());
    }

    // POST: /Books/Create
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(Book model)
    {
        await ValidateReferencesAsync(model);
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        model.Id = null;
        await _db.Books.InsertOneAsync(model);
        TempData["Message"] = "Đã thêm sách.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Edit/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id)
    {
        var book = await FindAsync(id);
        if (book == null) return NotFound();

        await LoadDropdownsAsync(book);
        return View(book);
    }

    // POST: /Books/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(string id, Book model)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        await ValidateReferencesAsync(model);
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model);
            return View(model);
        }

        model.Id = id;
        var result = await _db.Books.ReplaceOneAsync(b => b.Id == id, model);
        if (result.MatchedCount == 0) return NotFound();

        TempData["Message"] = "Đã cập nhật sách.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Delete/{id}
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(string id)
    {
        var book = await FindAsync(id);
        return book == null ? NotFound() : View(book);
    }

    // POST: /Books/Delete/{id}
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        await _db.Books.DeleteOneAsync(b => b.Id == id);
        TempData["Message"] = "Đã xóa sách.";
        return RedirectToAction(nameof(Index));
    }

    // ----------------- Helpers -----------------

    private async Task<Book?> FindAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        return await _db.Books.Find(b => b.Id == id).FirstOrDefaultAsync();
    }

    private async Task LoadDropdownsAsync(Book? book = null)
    {
        var categories = await _db.Categories.Find(_ => true).SortBy(c => c.Name).ToListAsync();
        var publishers = await _db.Publishers.Find(_ => true).SortBy(p => p.Name).ToListAsync();

        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), book?.CategoryId);
        ViewBag.Publishers = new SelectList(publishers, nameof(Publisher.Id), nameof(Publisher.Name), book?.PublisherId);
    }

    /// <summary>
    /// Kiểm tra category_id và publisher_id có tồn tại thật trong database.
    /// </summary>
    private async Task ValidateReferencesAsync(Book model)
    {
        if (!string.IsNullOrEmpty(model.CategoryId))
        {
            var ok = ObjectId.TryParse(model.CategoryId, out _) &&
                     await _db.Categories.CountDocumentsAsync(c => c.Id == model.CategoryId) > 0;
            if (!ok) ModelState.AddModelError(nameof(Book.CategoryId), "Thể loại không tồn tại");
        }

        if (!string.IsNullOrEmpty(model.PublisherId))
        {
            var ok = ObjectId.TryParse(model.PublisherId, out _) &&
                     await _db.Publishers.CountDocumentsAsync(p => p.Id == model.PublisherId) > 0;
            if (!ok) ModelState.AddModelError(nameof(Book.PublisherId), "Nhà xuất bản không tồn tại");
        }
    }
}

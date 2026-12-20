using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace BookStore.Data;

/// <summary>
/// Chèn dữ liệu mẫu khi các collection còn trống, để có sẵn dữ liệu demo.
/// </summary>
public static class DataSeeder
{
    /// <summary>
    /// Tạo unique index cho User và tạo tài khoản admin mặc định nếu chưa có admin nào.
    /// </summary>
    public static async Task SeedUsersAsync(MongoDbContext context, IPasswordHasher<AppUser> hasher, IConfiguration config)
    {
        var unique = new CreateIndexOptions { Unique = true };
        await context.Users.Indexes.CreateManyAsync(new[]
        {
            new CreateIndexModel<AppUser>(Builders<AppUser>.IndexKeys.Ascending(u => u.Username), unique),
            new CreateIndexModel<AppUser>(Builders<AppUser>.IndexKeys.Ascending(u => u.Email), unique)
        });

        if (await context.Users.CountDocumentsAsync(u => u.Role == Roles.Admin) > 0)
            return;

        var section = config.GetSection("DefaultAdmin");
        var admin = new AppUser
        {
            Username = (section["Username"] ?? "admin").ToLowerInvariant(),
            Email = (section["Email"] ?? "admin@gmail.com").ToLowerInvariant(),
            Role = Roles.Admin
        };
        admin.PasswordHash = hasher.HashPassword(admin, section["Password"] ?? "admin123");
        await context.Users.InsertOneAsync(admin);
    }

    public static async Task SeedAsync(MongoDbContext context)
    {
        if (await context.Categories.CountDocumentsAsync(FilterDefinition<Category>.Empty) > 0)
            return;

        var categories = new List<Category>
        {
            new() { Name = "Công nghệ thông tin", Description = "Sách lập trình, cơ sở dữ liệu, mạng máy tính" },
            new() { Name = "Văn học", Description = "Tiểu thuyết, truyện ngắn, thơ" },
            new() { Name = "Kinh tế", Description = "Quản trị, tài chính, marketing" }
        };
        await context.Categories.InsertManyAsync(categories);

        var publishers = new List<Publisher>
        {
            new() { Name = "NXB Trẻ", Email = "nxbtre@gmail.com" },
            new() { Name = "NXB Kim Đồng", Email = "nxbkimdong@gmail.com" },
            new() { Name = "NXB Giáo Dục", Email = "nxbgiaoduc@gmail.com" }
        };
        await context.Publishers.InsertManyAsync(publishers);

        // Sau InsertMany, driver đã gán Id cho từng đối tượng
        var books = new List<Book>
        {
            new() { Title = "Lập trình C# cơ bản", PublisherId = publishers[2].Id, CategoryId = categories[0].Id, Quantity = 20, Price = 120000 },
            new() { Title = "MongoDB thực hành", PublisherId = publishers[0].Id, CategoryId = categories[0].Id, Quantity = 15, Price = 150000 },
            new() { Title = "ASP.NET Core MVC", PublisherId = publishers[2].Id, CategoryId = categories[0].Id, Quantity = 10, Price = 180000 },
            new() { Title = "Dế Mèn phiêu lưu ký", PublisherId = publishers[1].Id, CategoryId = categories[1].Id, Quantity = 30, Price = 60000 },
            new() { Title = "Mắt biếc", PublisherId = publishers[0].Id, CategoryId = categories[1].Id, Quantity = 25, Price = 95000 },
            new() { Title = "Nguyên lý Marketing", PublisherId = publishers[0].Id, CategoryId = categories[2].Id, Quantity = 8, Price = 210000 }
        };
        await context.Books.InsertManyAsync(books);
    }
}

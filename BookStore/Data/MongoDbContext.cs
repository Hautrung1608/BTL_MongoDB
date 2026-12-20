using BookStore.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BookStore.Data;

/// <summary>
/// Cung cấp truy cập tới 3 collection: Category, Publisher, Book.
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> options)
    {
        var settings = options.Value;
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Category");
    public IMongoCollection<Publisher> Publishers => _database.GetCollection<Publisher>("Publisher");
    public IMongoCollection<Book> Books => _database.GetCollection<Book>("Book");
    public IMongoCollection<AppUser> Users => _database.GetCollection<AppUser>("User");
}

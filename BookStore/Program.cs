using System.Globalization;
using BookStore.Data;

// Dùng InvariantCulture để giá (decimal) dùng dấu "." thống nhất với ô <input type="number">,
// tránh lỗi khi Windows đặt vùng tiếng Việt (dấu thập phân là ",").
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Đọc cấu hình MongoDB từ appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// MongoDbContext dùng chung cho toàn ứng dụng (MongoClient là thread-safe)
builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Thêm dữ liệu mẫu nếu database đang trống
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    await DataSeeder.SeedAsync(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();

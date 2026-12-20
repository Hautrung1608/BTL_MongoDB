# BookStore – ASP.NET Core MVC + MongoDB

CRUD trên 3 collection `Category`, `Publisher`, `Book`; hiển thị toàn bộ sách, tìm sách theo tiêu đề và khoảng giá.

## Yêu cầu
- .NET 8 SDK: https://dotnet.microsoft.com/download
- MongoDB Community Server chạy ở `mongodb://localhost:27017` (hoặc MongoDB Atlas – sửa chuỗi kết nối trong `appsettings.json`).

## Chạy
```bash
cd BookStore
dotnet restore
dotnet run
```
Mở http://localhost:5000. Lần chạy đầu, nếu database `BookStoreDb` trống, ứng dụng tự thêm dữ liệu mẫu (3 thể loại, 3 NXB, 6 sách).

## Cấu trúc dữ liệu (MongoDB)
| Collection | Trường |
|---|---|
| Category  | `_id`, `name`, `description` |
| Publisher | `_id`, `name`, `email` |
| Book      | `_id`, `title`, `publisher_id` → Publisher, `category_id` → Category, `quantity`, `price` |

## Chức năng
| URL | Chức năng |
|---|---|
| `/Books` | Hiển thị toàn bộ sách (kèm tên thể loại, NXB) |
| `/Books?title=mongo` | Tìm theo tiêu đề (chứa chuỗi, không phân biệt hoa thường) |
| `/Books?minPrice=100000&maxPrice=200000` | Tìm theo khoảng giá (có thể kết hợp với tiêu đề) |
| `/Books/Create`, `/Edit/{id}`, `/Details/{id}`, `/Delete/{id}` | CRUD sách |
| `/Categories/...` | CRUD thể loại |
| `/Publishers/...` | CRUD nhà xuất bản |

Không xóa được thể loại hoặc NXB khi vẫn còn sách tham chiếu tới nó.

## Truy vấn MongoDB tương đương (mongosh)
```js
db.Book.find({})                                              // toàn bộ sách
db.Book.find({ title: { $regex: "mongo", $options: "i" } })   // theo tiêu đề
db.Book.find({ price: { $gte: 100000, $lte: 200000 } })       // theo giá
```

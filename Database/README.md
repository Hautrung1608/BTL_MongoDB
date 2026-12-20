# Dữ liệu MongoDB – database `BookStoreDb`

| File | Nội dung |
|---|---|
| `Category.json` | Collection **Category** (thể loại) |
| `Publisher.json` | Collection **Publisher** (nhà xuất bản) |
| `Book.json` | Collection **Book** (sách) – tham chiếu `category_id`, `publisher_id` |
| `User.json` | Collection **User** (tài khoản) – mật khẩu đã băm; admin mặc định: `admin` / `admin123` |
| `BookStoreDb.js` | Script mongosh tạo lại **toàn bộ** database (4 collection + index) |
| `import.bat` | Import 4 file JSON bằng `mongoimport` |

Các file JSON ở dạng MongoDB Extended JSON (`{"$oid": ...}`, `{"$numberDecimal": ...}`) nên giữ nguyên `_id`, kiểu ObjectId và kiểu Decimal128 của giá.

## Cách 1 – MongoDB Compass (giao diện)
1. Mở Compass, kết nối `mongodb://localhost:27017`.
2. Bấm **+** cạnh *Databases* → Database name: `BookStoreDb`, Collection name: `Category` → **Create Database**.
3. Tạo thêm các collection `Publisher`, `Book`, `User` (bấm **+** cạnh `BookStoreDb`).
4. Mở từng collection → **ADD DATA** → **Import JSON or CSV file** → chọn file `.json` trùng tên → **Import**.

## Cách 2 – Chạy script trong mongosh (nhanh nhất)
Mở tab **MONGOSH** ở đáy cửa sổ Compass (hoặc mongosh ngoài terminal), dán toàn bộ nội dung `BookStoreDb.js` rồi Enter. Hoặc:
```
mongosh "mongodb://localhost:27017" BookStoreDb.js
```
⚠️ Script **xóa** 4 collection cũ rồi tạo lại.

## Cách 3 – mongoimport (dòng lệnh)
```
mongoimport --uri mongodb://localhost:27017 --db BookStoreDb --collection Book --jsonArray --drop --file Book.json
```
(làm tương tự cho Category, Publisher, User), hoặc chạy `import.bat`.

> Không import thì cũng được: chạy ứng dụng với database trống, nó sẽ tự tạo dữ liệu mẫu và tài khoản admin.

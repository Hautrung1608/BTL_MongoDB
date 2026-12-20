// Script tao database BookStoreDb cho MongoDB.
// Cach chay: mo mongosh (hoac tab mongosh trong MongoDB Compass), dan toan bo noi dung file nay va Enter,
//   hoac chay lenh:  mongosh "mongodb://localhost:27017" BookStoreDb.js
// CANH BAO: script XOA (drop) 4 collection Category, Publisher, Book, User roi tao lai.
// Tai khoan admin mac dinh: admin / admin123

db = db.getSiblingDB("BookStoreDb");

// ===== Category =====
db.Category.drop();
db.Category.insertMany([
  {"_id":ObjectId("6b2744f59b1df77992db8300"),"name":"Công nghệ thông tin","description":"Sách lập trình, cơ sở dữ liệu, mạng máy tính"},
  {"_id":ObjectId("6b2744f59b1df77992db8301"),"name":"Văn học","description":"Tiểu thuyết, truyện ngắn, thơ"},
  {"_id":ObjectId("6b2744f59b1df77992db8302"),"name":"Kinh tế","description":"Quản trị, tài chính, marketing"},
  {"_id":ObjectId("6b2815cc8e33337bdfe724fd"),"name":"Test","description":"test"}
]);

// ===== Publisher =====
db.Publisher.drop();
db.Publisher.insertMany([
  {"_id":ObjectId("6b2744f59b1df77992db8303"),"name":"NXB Trẻ","email":"nxbtre@gmail.com"},
  {"_id":ObjectId("6b2744f59b1df77992db8304"),"name":"NXB Kim Đồng","email":"nxbkimdong@gmail.com"},
  {"_id":ObjectId("6b2744f59b1df77992db8305"),"name":"NXB Giáo Dục","email":"nxbgiaoduc@gmail.com"},
  {"_id":ObjectId("6b2815d88e33337bdfe724fe"),"name":"test","email":"test@gmail.com"}
]);

// ===== Book =====
db.Book.drop();
db.Book.insertMany([
  {"_id":ObjectId("6b2744f59b1df77992db8306"),"title":"Lập trình C# cơ bản","publisher_id":ObjectId("6b2744f59b1df77992db8305"),"category_id":ObjectId("6b2744f59b1df77992db8300"),"quantity":20,"price":NumberDecimal("120000")},
  {"_id":ObjectId("6b2744f59b1df77992db8307"),"title":"MongoDB thực hành","publisher_id":ObjectId("6b2744f59b1df77992db8303"),"category_id":ObjectId("6b2744f59b1df77992db8300"),"quantity":15,"price":NumberDecimal("150000")},
  {"_id":ObjectId("6b2744f59b1df77992db8308"),"title":"ASP.NET Core MVC","publisher_id":ObjectId("6b2744f59b1df77992db8305"),"category_id":ObjectId("6b2744f59b1df77992db8300"),"quantity":10,"price":NumberDecimal("180000")},
  {"_id":ObjectId("6b2744f59b1df77992db8309"),"title":"Dế Mèn phiêu lưu ký","publisher_id":ObjectId("6b2744f59b1df77992db8304"),"category_id":ObjectId("6b2744f59b1df77992db8301"),"quantity":30,"price":NumberDecimal("60000")},
  {"_id":ObjectId("6b2744f59b1df77992db830a"),"title":"Mắt biếc","publisher_id":ObjectId("6b2744f59b1df77992db8303"),"category_id":ObjectId("6b2744f59b1df77992db8301"),"quantity":25,"price":NumberDecimal("95000")},
  {"_id":ObjectId("6b2744f59b1df77992db830b"),"title":"Nguyên lý Marketing","publisher_id":ObjectId("6b2744f59b1df77992db8303"),"category_id":ObjectId("6b2744f59b1df77992db8302"),"quantity":8,"price":NumberDecimal("210000")},
  {"_id":ObjectId("6b2815b28e33337bdfe724fc"),"title":"abc","publisher_id":ObjectId("6b2744f59b1df77992db8303"),"category_id":ObjectId("6b2744f59b1df77992db8301"),"quantity":11,"price":NumberDecimal("110000")},
  {"_id":ObjectId("6b2815f08e33337bdfe724ff"),"title":"test","publisher_id":ObjectId("6b2815d88e33337bdfe724fe"),"category_id":ObjectId("6b2815cc8e33337bdfe724fd"),"quantity":50,"price":NumberDecimal("1000000")}
]);

// ===== User =====
db.User.drop();
db.User.insertMany([
  {"_id":ObjectId("6b28157d8e33337bdfe724fb"),"username":"admin","email":"admin@gmail.com","password_hash":"AQAAAAIAAYagAAAAEMTRTC3JupgmHsYW2Fga7jDZR3kuY/gkg8LqmZyK8wQFaQhn5W3MIuwrG7dmx+Ixvw==","role":"Admin","created_at":ISODate("2026-12-20T17:50:53.129Z")}
]);

// Unique index cho tai khoan (ung dung cung tu tao khi khoi dong)
db.User.createIndex({ username: 1 }, { unique: true });
db.User.createIndex({ email: 1 }, { unique: true });

print("Category: " + db.Category.countDocuments() + ", Publisher: " + db.Publisher.countDocuments() + ", Book: " + db.Book.countDocuments() + ", User: " + db.User.countDocuments());

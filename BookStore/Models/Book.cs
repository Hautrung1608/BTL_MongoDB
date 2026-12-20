using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BookStore.Models;

public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("title")]
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(200)]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    // Tham chiếu tới collection Publisher
    [BsonElement("publisher_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Vui lòng chọn nhà xuất bản")]
    [Display(Name = "Nhà xuất bản")]
    public string? PublisherId { get; set; }

    // Tham chiếu tới collection Category
    [BsonElement("category_id")]
    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Vui lòng chọn thể loại")]
    [Display(Name = "Thể loại")]
    public string? CategoryId { get; set; }

    [BsonElement("quantity")]
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải >= 0")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; }

    [BsonElement("price")]
    [BsonRepresentation(BsonType.Decimal128)]
    [Range(0, 1_000_000_000, ErrorMessage = "Giá phải >= 0")]
    [Display(Name = "Giá (VNĐ)")]
    public decimal Price { get; set; }
}

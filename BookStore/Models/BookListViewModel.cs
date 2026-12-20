namespace BookStore.Models;

/// <summary>
/// Một dòng hiển thị trong danh sách sách (kèm tên thể loại, tên NXB).
/// </summary>
public class BookRow
{
    public Book Book { get; set; } = new();
    public string CategoryName { get; set; } = "";
    public string PublisherName { get; set; } = "";
}

/// <summary>
/// Dữ liệu cho trang danh sách sách + form tìm kiếm.
/// </summary>
public class BookListViewModel
{
    public string? Title { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<BookRow> Books { get; set; } = new();
}

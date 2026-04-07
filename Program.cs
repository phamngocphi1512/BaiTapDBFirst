using BtDbFirst.Models; // Gọi thư mục Models ra

Console.OutputEncoding = System.Text.Encoding.UTF8; // Để hiển thị tiếng Việt
Console.WriteLine("--- KẾT QUẢ TỪ DATABASE ---");

// Khởi tạo kết nối DB
using (var db = new TruongHocDbContext())
{
    // Lấy danh sách học sinh
    var danhSach = db.HocSinhs.ToList();
    Console.WriteLine($"Tổng số học sinh: {danhSach.Count}");

    // In ra màn hình
    foreach (var hs in danhSach)
    {
        Console.WriteLine($"- ID: {hs.Id} | Tên: {hs.TenHocSinh} | Email: {hs.Email}");
    }
}
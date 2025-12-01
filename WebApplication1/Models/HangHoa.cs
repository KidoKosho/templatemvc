using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public partial class HangHoa
{

    public int MaHang { get; set; }

    public int MaLoai { get; set; }

    public string TenHang { get; set; } = null!;
    [Range(100.00, 5000.00, ErrorMessage = "Giá phải nằm trong khoảng từ 100 đến 5000.")]
    public decimal? Gia { get; set; }
    [RegularExpression(@"^.*\.(jpg|png|gif|tiff|jpeg)$",
                          ErrorMessage = "Đuôi file ảnh phải là: .jpg, .png, .gif, .tiff hoặc .jpeg")]
    public string? Anh { get; set; }

    public virtual LoaiHang? MaLoaiNavigation { get; set; }
}

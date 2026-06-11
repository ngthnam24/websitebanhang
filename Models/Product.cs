using System.ComponentModel.DataAnnotations;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Model Sản phẩm
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá sản phẩm")]
        [Range(0.01, 999999999999.99, ErrorMessage = "Giá sản phẩm phải từ 0,01 VNĐ đến 999.999.999.999,99 VNĐ")]
        [Display(Name = "Giá (VNĐ)")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        // Quan hệ: Sản phẩm thuộc một danh mục
        public Category? Category { get; set; }

        // Quan hệ: Một sản phẩm có nhiều ảnh
        public List<ProductImage>? Images { get; set; }
    }
}

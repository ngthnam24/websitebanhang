using System.ComponentModel.DataAnnotations;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Model Danh mục sản phẩm
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(50, ErrorMessage = "Tên danh mục không được vượt quá 50 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; } = string.Empty;

        // Quan hệ: Một danh mục có nhiều sản phẩm
        public List<Product>? Products { get; set; }
    }
}

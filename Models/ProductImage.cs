namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Model Ảnh sản phẩm
    /// </summary>
    public class ProductImage
    {
        public int Id { get; set; }

        public string Url { get; set; } = string.Empty;

        public int ProductId { get; set; }

        // Quan hệ: Ảnh thuộc về một sản phẩm
        public Product? Product { get; set; }
    }
}

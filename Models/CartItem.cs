namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Model đại diện cho một mặt hàng trong giỏ hàng
    /// </summary>
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Tổng tiền của mặt hàng này (Số lượng x Đơn giá)
        /// </summary>
        public decimal Total => Price * Quantity;
    }
}

using WebsiteBanHang.Models;

namespace WebsiteBanHang.Models
{
    /// <summary>
    /// Lớp khởi tạo dữ liệu mẫu cho CSDL
    /// </summary>
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Chỉ tạo dữ liệu mẫu nếu CSDL trống
            if (context.Categories.Any() || context.Products.Any())
            {
                return;
            }

            // Tạo danh mục mẫu
            var categories = new Category[]
            {
                new Category { Name = "Dép" },
                new Category { Name = "Giày thể thao" },
                new Category { Name = "Giày tây" },
                new Category { Name = "Giày cao gót" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            // Tạo sản phẩm mẫu
            var products = new Product[]
            {
                new Product
                {
                    Name = "Dép Tổ Ong Cao Cấp",
                    Price = 150000,
                    Description = "Dép tổ ong cao cấp, chất liệu nhựa dẻo bền đẹp, êm chân, chống trơn trượt. Phù hợp đi trong nhà và ngoài trời.",
                    ImageUrl = "/images/dep-to-ong.jpg",
                    CategoryId = categories[0].Id
                },
                new Product
                {
                    Name = "Dép Xỏ Ngón Thời Trang",
                    Price = 89000,
                    Description = "Dép xỏ ngón thời trang nam nữ, đế cao su chống trượt, quai vải bền chắc. Phong cách trẻ trung, năng động.",
                    ImageUrl = "/images/dep-xo-ngon.jpg",
                    CategoryId = categories[0].Id
                },
                new Product
                {
                    Name = "Dép Crocs Bản Gốc",
                    Price = 450000,
                    Description = "Dép crocs chính hãng, chất liệu Croslite độc quyền siêu nhẹ, êm chân, kháng khuẩn. Thiết kế thông thoáng.",
                    ImageUrl = "/images/dep-crocs.jpg",
                    CategoryId = categories[0].Id
                },
                new Product
                {
                    Name = "Giày Thể Thao Nike Air Max",
                    Price = 3200000,
                    Description = "Giày thể thao Nike Air Max chính hãng, đệm khí Air Max êm ái, đế cao su chống mài mòn. Thiết kế năng động.",
                    ImageUrl = "/images/nike-airmax.jpg",
                    CategoryId = categories[1].Id
                },
                new Product
                {
                    Name = "Giày Thể Thao Adidas Ultraboost",
                    Price = 4500000,
                    Description = "Giày thể thao Adidas Ultraboost, công nghệ Boost đàn hồi vượt trội, thân giày Primeknit co giãn thoải mái.",
                    ImageUrl = "/images/adidas-ultraboost.jpg",
                    CategoryId = categories[1].Id
                },
                new Product
                {
                    Name = "Giày Tây Da Bò Ý",
                    Price = 1800000,
                    Description = "Giày tây da bò Ý cao cấp, đế da thật, mũi nhọn thanh lịch. Phù hợp đi tiệc, công sở.",
                    ImageUrl = "/images/giay-tay.jpg",
                    CategoryId = categories[2].Id
                },
                new Product
                {
                    Name = "Giày Cao Gót Đính Đá",
                    Price = 950000,
                    Description = "Giày cao gót đính đá sang trọng, gót 7cm vững chãi, đế chống trượt. Tôn dáng, quyến rũ.",
                    ImageUrl = "/images/giay-cao-got.jpg",
                    CategoryId = categories[3].Id
                },
                new Product
                {
                    Name = "Dép Đi Biển Siêu Nhẹ",
                    Price = 120000,
                    Description = "Dép đi biển siêu nhẹ, chất liệu EVA nổi trên nước, chống trượt tuyệt đối. Đa dạng màu sắc.",
                    ImageUrl = "/images/dep-bien.jpg",
                    CategoryId = categories[0].Id
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}

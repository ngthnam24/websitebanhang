using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebsiteBanHang.Models;
using WebsiteBanHang.Repositories;

namespace WebsiteBanHang.Controllers
{
    /// <summary>
    /// Controller quản lý Sản phẩm (CRUD)
    /// </summary>
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        // Hằng số: kích thước ảnh chuẩn 700x700 (theo yêu cầu bài 3)
        private const int MAX_IMAGE_WIDTH = 700;
        private const int MAX_IMAGE_HEIGHT = 700;

        // Hằng số: giới hạn giá tối đa 1000 tỉ VNĐ (1.000.000.000.000)
        private const decimal MAX_PRICE = 999999999999;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        // ==================== HIỂN THỊ DANH SÁCH ====================

        /// <summary>
        /// Hiển thị danh sách toàn bộ sản phẩm
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        // ==================== XEM CHI TIẾT ====================

        /// <summary>
        /// Hiển thị chi tiết một sản phẩm
        /// </summary>
        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // ==================== THÊM SẢN PHẨM ====================

        /// <summary>
        /// Hiển thị form thêm sản phẩm mới (GET)
        /// </summary>
        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.MaxPrice = MAX_PRICE;
            return View();
        }

        /// <summary>
        /// Xử lý thêm sản phẩm mới (POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product product, IFormFile? imageFile, string? imageUrl)
        {
            // Kiểm tra giá không vượt quá 1000 tỉ VNĐ
            if (product.Price > MAX_PRICE)
            {
                ModelState.AddModelError("Price",
                    $"Giá sản phẩm không được vượt quá {MAX_PRICE:N0} VNĐ (1.000 tỉ VNĐ). Vui lòng nhập giá thấp hơn.");
            }

            if (ModelState.IsValid)
            {
                // Xử lý ảnh: ưu tiên upload file, sau đó đến link URL
                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImageUrl = await SaveImageFile(imageFile);
                }
                else if (!string.IsNullOrWhiteSpace(imageUrl))
                {
                    product.ImageUrl = imageUrl.Trim();
                }

                await _productRepository.AddAsync(product);
                TempData["SuccessMessage"] = $"Đã thêm sản phẩm \"{product.Name}\" thành công!";
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, load lại danh sách danh mục
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.MaxPrice = MAX_PRICE;
            return View(product);
        }

        // ==================== CẬP NHẬT SẢN PHẨM ====================

        /// <summary>
        /// Hiển thị form cập nhật sản phẩm (GET)
        /// </summary>
        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            ViewBag.MaxPrice = MAX_PRICE;
            return View(product);
        }

        /// <summary>
        /// Xử lý cập nhật sản phẩm (POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Product product, IFormFile? imageFile, string? imageUrl)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            // Kiểm tra giá không vượt quá 1000 tỉ VNĐ
            if (product.Price > MAX_PRICE)
            {
                ModelState.AddModelError("Price",
                    $"Giá sản phẩm không được vượt quá {MAX_PRICE:N0} VNĐ (1.000 tỉ VNĐ). Vui lòng nhập giá thấp hơn.");
            }

            if (ModelState.IsValid)
            {
                // Lấy sản phẩm hiện tại từ CSDL
                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Cập nhật các thuộc tính
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;

                // Xử lý ảnh: ưu tiên upload file, sau đó đến link URL
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Xóa ảnh cũ nếu là ảnh local (bắt đầu bằng /images/)
                    if (!string.IsNullOrEmpty(existingProduct.ImageUrl) && existingProduct.ImageUrl.StartsWith("/images/"))
                    {
                        DeleteOldImage(existingProduct.ImageUrl);
                    }
                    existingProduct.ImageUrl = await SaveImageFile(imageFile);
                }
                else if (!string.IsNullOrWhiteSpace(imageUrl))
                {
                    // Dùng link URL mới (có thể là URL bên ngoài)
                    // Xóa ảnh cũ nếu là ảnh local
                    if (!string.IsNullOrEmpty(existingProduct.ImageUrl) && existingProduct.ImageUrl.StartsWith("/images/"))
                    {
                        DeleteOldImage(existingProduct.ImageUrl);
                    }
                    existingProduct.ImageUrl = imageUrl.Trim();
                }
                // Nếu cả hai đều trống -> giữ nguyên ảnh cũ

                await _productRepository.UpdateAsync(existingProduct);
                TempData["SuccessMessage"] = $"Đã cập nhật sản phẩm \"{product.Name}\" thành công!";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            ViewBag.MaxPrice = MAX_PRICE;
            return View(product);
        }

        // ==================== XÓA SẢN PHẨM ====================

        /// <summary>
        /// Hiển thị form xác nhận xóa sản phẩm (GET)
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        /// <summary>
        /// Xử lý xóa sản phẩm (POST)
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                // Xóa ảnh của sản phẩm
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    DeleteOldImage(product.ImageUrl);
                }
            }

            await _productRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ==================== PHƯƠNG THỨC HỖ TRỢ ====================

        /// <summary>
        /// Lưu file ảnh vào thư mục wwwroot/images với kích thước 700x700
        /// </summary>
        private async Task<string> SaveImageFile(IFormFile imageFile)
        {
            // Tạo tên file duy nhất để tránh trùng lặp
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

            // Tạo thư mục nếu chưa tồn tại
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, fileName);

            // Lưu file ảnh
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            // Trả về đường dẫn tương đối
            return $"/images/{fileName}";
        }

        /// <summary>
        /// Xóa ảnh cũ khỏi thư mục
        /// </summary>
        private void DeleteOldImage(string imageUrl)
        {
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}

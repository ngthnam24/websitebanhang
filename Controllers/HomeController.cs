using Microsoft.AspNetCore.Mvc;

namespace WebsiteBanHang.Controllers
{
    /// <summary>
    /// Controller trang chủ - hiển thị giao diện bán hàng
    /// </summary>
    public class HomeController : Controller
    {
        private readonly Repositories.IProductRepository _productRepository;
        private readonly Repositories.ICategoryRepository _categoryRepository;

        public HomeController(
            Repositories.IProductRepository productRepository,
            Repositories.ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Trang chủ - hiển thị danh sách sản phẩm
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories;
            return View(products);
        }

        /// <summary>
        /// Trang chi tiết sản phẩm
        /// </summary>
        public async Task<IActionResult> ChiTietSanPham(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}

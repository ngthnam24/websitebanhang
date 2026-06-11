using WebsiteBanHang.Models;

namespace WebsiteBanHang.Repositories
{
    /// <summary>
    /// Interface định nghĩa các thao tác với Sản phẩm
    /// </summary>
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}

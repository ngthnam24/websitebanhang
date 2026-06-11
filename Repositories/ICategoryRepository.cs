using WebsiteBanHang.Models;

namespace WebsiteBanHang.Repositories
{
    /// <summary>
    /// Interface định nghĩa các thao tác với Danh mục
    /// </summary>
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}

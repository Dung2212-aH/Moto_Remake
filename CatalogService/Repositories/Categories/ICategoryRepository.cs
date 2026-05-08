using CatalogService.Entities;

namespace CatalogService.Repositories.Categories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<List<Category>> GetActiveAsync();
    Task<List<Category>> GetRootCategoriesAsync(bool activeOnly = true);
    Task<List<Category>> GetChildrenAsync(int maDanhMucCha, bool activeOnly = true);
    Task<Category?> GetByIdAsync(int maDanhMuc);
    Task<Category?> GetBySlugAsync(string slug);
    Task<bool> ExistsByIdAsync(int maDanhMuc);
    Task<bool> SlugExistsAsync(string slug, int? excludeMaDanhMuc = null);
}

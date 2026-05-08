using CatalogService.DTOs.Products;
using CatalogService.Entities;

namespace CatalogService.Repositories.Products;

public interface IProductRepository
{
    IQueryable<Product> QueryProducts(ProductSearchDto search);
    Task<int> CountProductsAsync(ProductSearchDto search);
    Task<List<Product>> GetProductsAsync(ProductSearchDto search);
    Task<Product?> GetByIdAsync(int maSanPham);
    Task<Product?> GetBySlugAsync(string slug);
    Task<List<ProductVariant>> GetVariantsByProductIdAsync(int maSanPham);
    Task<List<ProductImage>> GetImagesByProductIdAsync(int maSanPham);
    Task<bool> ExistsByIdAsync(int maSanPham);
    Task<bool> SlugExistsAsync(string slug, int? excludeMaSanPham = null);
    Task<bool> BusinessCodeExistsAsync(string maSanPhamKinhDoanh, int? excludeMaSanPham = null);
}

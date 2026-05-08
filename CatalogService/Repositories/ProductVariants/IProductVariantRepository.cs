using CatalogService.Entities;

namespace CatalogService.Repositories.ProductVariants;

public interface IProductVariantRepository
{
    // Lấy danh sách biến thể theo sản phẩm.
    Task<List<ProductVariant>> GetByProductIdAsync(int maSanPham);

    // Lấy các biến thể đang bán theo sản phẩm.
    Task<List<ProductVariant>> GetActiveByProductIdAsync(int maSanPham);

    // Lấy biến thể sản phẩm theo mã.
    Task<ProductVariant?> GetByIdAsync(int maBienSanPham);

    // Lấy biến thể sản phẩm theo SKU.
    Task<ProductVariant?> GetBySkuAsync(string sku);

    // Kiểm tra biến thể có tồn tại theo mã.
    Task<bool> ExistsByIdAsync(int maBienSanPham);

    // Kiểm tra SKU biến thể đã tồn tại.
    Task<bool> SkuExistsAsync(string sku, int? excludeMaBienSanPham = null);
}

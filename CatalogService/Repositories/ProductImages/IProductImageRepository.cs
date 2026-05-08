using CatalogService.Entities;

namespace CatalogService.Repositories.ProductImages;

public interface IProductImageRepository
{
    // Lấy danh sách ảnh theo sản phẩm.
    Task<List<ProductImage>> GetByProductIdAsync(int maSanPham);

    // Lấy danh sách ảnh theo biến thể sản phẩm.
    Task<List<ProductImage>> GetByVariantIdAsync(int maBienSanPham);

    // Lấy ảnh sản phẩm theo mã ảnh.
    Task<ProductImage?> GetByIdAsync(int maAnhSanPham);

    // Lấy ảnh chính của sản phẩm.
    Task<ProductImage?> GetMainImageByProductIdAsync(int maSanPham);

    // Kiểm tra ảnh sản phẩm có tồn tại theo mã.
    Task<bool> ExistsByIdAsync(int maAnhSanPham);

    // Kiểm tra sản phẩm đã có ảnh chính hay chưa.
    Task<bool> ProductHasMainImageAsync(int maSanPham, int? excludeMaAnhSanPham = null);
}

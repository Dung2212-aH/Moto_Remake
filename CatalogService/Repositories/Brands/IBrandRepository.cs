using CatalogService.Entities;

namespace CatalogService.Repositories.Brands;

public interface IBrandRepository
{
    // Lấy tất cả hãng xe.
    Task<List<Brand>> GetAllAsync();

    // Lấy các hãng xe đang hoạt động.
    Task<List<Brand>> GetActiveAsync();

    // Lấy hãng xe theo mã.
    Task<Brand?> GetByIdAsync(int maHangXe);

    // Lấy hãng xe theo slug.
    Task<Brand?> GetBySlugAsync(string slug);

    // Kiểm tra hãng xe có tồn tại theo mã.
    Task<bool> ExistsByIdAsync(int maHangXe);

    // Kiểm tra slug hãng xe đã tồn tại.
    Task<bool> SlugExistsAsync(string slug, int? excludeMaHangXe = null);

    // Kiểm tra tên hãng xe đã tồn tại.
    Task<bool> NameExistsAsync(string tenHang, int? excludeMaHangXe = null);
}

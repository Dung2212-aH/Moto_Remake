using CatalogService.Entities;

namespace CatalogService.Repositories.VehicleModels;

public interface IVehicleModelRepository
{
    // Lấy tất cả dòng xe.
    Task<List<VehicleModel>> GetAllAsync();

    // Lấy các dòng xe đang hoạt động.
    Task<List<VehicleModel>> GetActiveAsync();

    // Lấy danh sách dòng xe theo hãng xe.
    Task<List<VehicleModel>> GetByBrandIdAsync(int maHangXe, bool activeOnly = true);

    // Lấy dòng xe theo mã.
    Task<VehicleModel?> GetByIdAsync(int maDongXe);

    // Lấy dòng xe theo slug.
    Task<VehicleModel?> GetBySlugAsync(string slug);

    // Kiểm tra dòng xe có tồn tại theo mã.
    Task<bool> ExistsByIdAsync(int maDongXe);

    // Kiểm tra slug dòng xe đã tồn tại.
    Task<bool> SlugExistsAsync(string slug, int? excludeMaDongXe = null);

    // Kiểm tra tên dòng xe đã tồn tại trong cùng hãng.
    Task<bool> NameExistsInBrandAsync(int maHangXe, string tenDongXe, int? excludeMaDongXe = null);
}

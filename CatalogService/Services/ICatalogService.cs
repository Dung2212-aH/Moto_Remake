using CatalogService.DTOs.Brands;
using CatalogService.DTOs.Categories;
using CatalogService.DTOs.Common;
using CatalogService.DTOs.Products;
using CatalogService.DTOs.VehicleModels;

namespace CatalogService.Services;

public interface ICatalogService
{
    // Lấy danh sách danh mục.
    Task<List<CategoryDto>> GetCategoriesAsync(bool activeOnly = true);

    // Lấy danh mục theo mã.
    Task<CategoryDto?> GetCategoryByIdAsync(int maDanhMuc);

    // Lấy danh sách hãng xe.
    Task<List<BrandDto>> GetBrandsAsync(bool activeOnly = true);

    // Lấy danh sách dòng xe, có thể lọc theo hãng xe.
    Task<List<VehicleModelDto>> GetVehicleModelsAsync(int? maHangXe = null, bool activeOnly = true);

    // Tìm kiếm và phân trang danh sách sản phẩm.
    Task<PagedResultDto<ProductListItemDto>> GetProductsAsync(ProductSearchDto search);

    // Lấy chi tiết sản phẩm theo mã.
    Task<ProductDetailDto?> GetProductByIdAsync(int maSanPham);

    // Lấy chi tiết sản phẩm theo slug.
    Task<ProductDetailDto?> GetProductBySlugAsync(string slug);
}

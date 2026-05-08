using CatalogService.Data;
using CatalogService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Repositories.ProductVariants;

public class ProductVariantRepository : IProductVariantRepository
{
    private readonly CatalogDbContext _dbContext;

    public ProductVariantRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ProductVariant>> GetByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductVariants
            .AsNoTracking()
            .Where(v => v.MaSanPham == maSanPham)
            .OrderBy(v => v.MaBienSanPham)
            .ToListAsync();
    }

    public async Task<List<ProductVariant>> GetActiveByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductVariants
            .AsNoTracking()
            .Where(v => v.MaSanPham == maSanPham && v.TrangThai == "Available")
            .OrderBy(v => v.MaBienSanPham)
            .ToListAsync();
    }

    public async Task<ProductVariant?> GetByIdAsync(int maBienSanPham)
    {
        return await _dbContext.ProductVariants
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.MaBienSanPham == maBienSanPham);
    }

    public async Task<ProductVariant?> GetBySkuAsync(string sku)
    {
        return await _dbContext.ProductVariants
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.SKU == sku);
    }

    public async Task<bool> ExistsByIdAsync(int maBienSanPham)
    {
        return await _dbContext.ProductVariants.AnyAsync(v => v.MaBienSanPham == maBienSanPham);
    }

    public async Task<bool> SkuExistsAsync(string sku, int? excludeMaBienSanPham = null)
    {
        var query = _dbContext.ProductVariants.Where(v => v.SKU == sku);

        if (excludeMaBienSanPham.HasValue)
        {
            query = query.Where(v => v.MaBienSanPham != excludeMaBienSanPham.Value);
        }

        return await query.AnyAsync();
    }
}

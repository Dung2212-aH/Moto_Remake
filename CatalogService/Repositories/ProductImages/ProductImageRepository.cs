using CatalogService.Data;
using CatalogService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Repositories.ProductImages;

public class ProductImageRepository : IProductImageRepository
{
    private readonly CatalogDbContext _dbContext;

    public ProductImageRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ProductImage>> GetByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductImages
            .AsNoTracking()
            .Where(i => i.MaSanPham == maSanPham)
            .OrderByDescending(i => i.LaAnhChinh)
            .ThenBy(i => i.ThuTuHienThi)
            .ThenBy(i => i.MaAnhSanPham)
            .ToListAsync();
    }

    public async Task<List<ProductImage>> GetByVariantIdAsync(int maBienSanPham)
    {
        return await _dbContext.ProductImages
            .AsNoTracking()
            .Where(i => i.MaBienSanPham == maBienSanPham)
            .OrderByDescending(i => i.LaAnhChinh)
            .ThenBy(i => i.ThuTuHienThi)
            .ThenBy(i => i.MaAnhSanPham)
            .ToListAsync();
    }

    public async Task<ProductImage?> GetByIdAsync(int maAnhSanPham)
    {
        return await _dbContext.ProductImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.MaAnhSanPham == maAnhSanPham);
    }

    public async Task<ProductImage?> GetMainImageByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductImages
            .AsNoTracking()
            .Where(i => i.MaSanPham == maSanPham && i.LaAnhChinh)
            .OrderBy(i => i.ThuTuHienThi)
            .ThenBy(i => i.MaAnhSanPham)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByIdAsync(int maAnhSanPham)
    {
        return await _dbContext.ProductImages.AnyAsync(i => i.MaAnhSanPham == maAnhSanPham);
    }

    public async Task<bool> ProductHasMainImageAsync(int maSanPham, int? excludeMaAnhSanPham = null)
    {
        var query = _dbContext.ProductImages.Where(i => i.MaSanPham == maSanPham && i.LaAnhChinh);

        if (excludeMaAnhSanPham.HasValue)
        {
            query = query.Where(i => i.MaAnhSanPham != excludeMaAnhSanPham.Value);
        }

        return await query.AnyAsync();
    }
}

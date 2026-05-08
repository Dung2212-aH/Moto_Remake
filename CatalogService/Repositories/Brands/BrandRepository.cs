using CatalogService.Data;
using CatalogService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Repositories.Brands;

public class BrandRepository : IBrandRepository
{
    private readonly CatalogDbContext _dbContext;

    public BrandRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Brand>> GetAllAsync()
    {
        return await _dbContext.Brands
            .AsNoTracking()
            .OrderBy(b => b.TenHang)
            .ToListAsync();
    }

    public async Task<List<Brand>> GetActiveAsync()
    {
        return await _dbContext.Brands
            .AsNoTracking()
            .Where(b => b.DangHoatDong)
            .OrderBy(b => b.TenHang)
            .ToListAsync();
    }

    public async Task<Brand?> GetByIdAsync(int maHangXe)
    {
        return await _dbContext.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.MaHangXe == maHangXe);
    }

    public async Task<Brand?> GetBySlugAsync(string slug)
    {
        return await _dbContext.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Slug == slug);
    }

    public async Task<bool> ExistsByIdAsync(int maHangXe)
    {
        return await _dbContext.Brands.AnyAsync(b => b.MaHangXe == maHangXe);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeMaHangXe = null)
    {
        var query = _dbContext.Brands.Where(b => b.Slug == slug);

        if (excludeMaHangXe.HasValue)
        {
            query = query.Where(b => b.MaHangXe != excludeMaHangXe.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> NameExistsAsync(string tenHang, int? excludeMaHangXe = null)
    {
        var query = _dbContext.Brands.Where(b => b.TenHang == tenHang);

        if (excludeMaHangXe.HasValue)
        {
            query = query.Where(b => b.MaHangXe != excludeMaHangXe.Value);
        }

        return await query.AnyAsync();
    }
}

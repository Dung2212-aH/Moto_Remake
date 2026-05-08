using CatalogService.Data;
using CatalogService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Repositories.Categories;

public class CategoryRepository : ICategoryRepository
{
    private readonly CatalogDbContext _dbContext;

    public CategoryRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.ThuTuHienThi)
            .ThenBy(c => c.TenDanhMuc)
            .ToListAsync();
    }

    public async Task<List<Category>> GetActiveAsync()
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.DangHoatDong)
            .OrderBy(c => c.ThuTuHienThi)
            .ThenBy(c => c.TenDanhMuc)
            .ToListAsync();
    }

    public async Task<List<Category>> GetRootCategoriesAsync(bool activeOnly = true)
    {
        var query = _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.MaDanhMucCha == null);

        if (activeOnly)
        {
            query = query.Where(c => c.DangHoatDong);
        }

        return await query
            .OrderBy(c => c.ThuTuHienThi)
            .ThenBy(c => c.TenDanhMuc)
            .ToListAsync();
    }

    public async Task<List<Category>> GetChildrenAsync(int maDanhMucCha, bool activeOnly = true)
    {
        var query = _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.MaDanhMucCha == maDanhMucCha);

        if (activeOnly)
        {
            query = query.Where(c => c.DangHoatDong);
        }

        return await query
            .OrderBy(c => c.ThuTuHienThi)
            .ThenBy(c => c.TenDanhMuc)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int maDanhMuc)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.MaDanhMuc == maDanhMuc);
    }

    public async Task<Category?> GetBySlugAsync(string slug)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Slug == slug);
    }

    public async Task<bool> ExistsByIdAsync(int maDanhMuc)
    {
        return await _dbContext.Categories.AnyAsync(c => c.MaDanhMuc == maDanhMuc);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeMaDanhMuc = null)
    {
        var query = _dbContext.Categories.Where(c => c.Slug == slug);

        if (excludeMaDanhMuc.HasValue)
        {
            query = query.Where(c => c.MaDanhMuc != excludeMaDanhMuc.Value);
        }

        return await query.AnyAsync();
    }
}

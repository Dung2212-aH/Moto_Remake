using CatalogService.Data;
using CatalogService.DTOs.Products;
using CatalogService.Entities;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Repositories.Products;

public class ProductRepository : IProductRepository
{
    private readonly CatalogDbContext _dbContext;

    public ProductRepository(CatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IQueryable<Product> QueryProducts(ProductSearchDto search)
    {
        var query = _dbContext.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            var keyword = search.Keyword.Trim();
            query = query.Where(p =>
                p.TenSanPham.Contains(keyword) ||
                p.MaSanPhamKinhDoanh.Contains(keyword) ||
                p.Slug.Contains(keyword));
        }

        if (search.MaDanhMuc.HasValue)
        {
            query = query.Where(p => p.MaDanhMuc == search.MaDanhMuc.Value);
        }

        if (search.MaHangXe.HasValue)
        {
            query = query.Where(p => p.MaHangXe == search.MaHangXe.Value);
        }

        if (search.MaDongXe.HasValue)
        {
            query = query.Where(p => p.MaDongXe == search.MaDongXe.Value);
        }

        if (search.MaShowroom.HasValue)
        {
            query = query.Where(p => p.MaShowroom == search.MaShowroom.Value);
        }

        if (!string.IsNullOrWhiteSpace(search.LoaiSanPham))
        {
            var loaiSanPham = search.LoaiSanPham.Trim();
            query = query.Where(p => p.LoaiSanPham == loaiSanPham);
        }

        if (search.GiaTu.HasValue)
        {
            query = query.Where(p => (p.GiaKhuyenMai ?? p.GiaGoc) >= search.GiaTu.Value);
        }

        if (search.GiaDen.HasValue)
        {
            query = query.Where(p => (p.GiaKhuyenMai ?? p.GiaGoc) <= search.GiaDen.Value);
        }

        if (search.DangHoatDong.HasValue)
        {
            query = query.Where(p => p.DangHoatDong == search.DangHoatDong.Value);
        }

        return query.OrderByDescending(p => p.NgayTao);
    }

    public async Task<int> CountProductsAsync(ProductSearchDto search)
    {
        return await QueryProducts(search).CountAsync();
    }

    public async Task<List<Product>> GetProductsAsync(ProductSearchDto search)
    {
        var page = search.Page <= 0 ? 1 : search.Page;
        var pageSize = search.PageSize <= 0 ? 20 : search.PageSize;

        return await QueryProducts(search)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int maSanPham)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.MaSanPham == maSanPham);
    }

    public async Task<Product?> GetBySlugAsync(string slug)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug);
    }

    public async Task<List<ProductVariant>> GetVariantsByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductVariants
            .AsNoTracking()
            .Where(v => v.MaSanPham == maSanPham)
            .OrderBy(v => v.MaBienSanPham)
            .ToListAsync();
    }

    public async Task<List<ProductImage>> GetImagesByProductIdAsync(int maSanPham)
    {
        return await _dbContext.ProductImages
            .AsNoTracking()
            .Where(i => i.MaSanPham == maSanPham)
            .OrderByDescending(i => i.LaAnhChinh)
            .ThenBy(i => i.ThuTuHienThi)
            .ThenBy(i => i.MaAnhSanPham)
            .ToListAsync();
    }

    public async Task<bool> ExistsByIdAsync(int maSanPham)
    {
        return await _dbContext.Products.AnyAsync(p => p.MaSanPham == maSanPham);
    }

    public async Task<bool> SlugExistsAsync(string slug, int? excludeMaSanPham = null)
    {
        var query = _dbContext.Products.Where(p => p.Slug == slug);

        if (excludeMaSanPham.HasValue)
        {
            query = query.Where(p => p.MaSanPham != excludeMaSanPham.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> BusinessCodeExistsAsync(string maSanPhamKinhDoanh, int? excludeMaSanPham = null)
    {
        var query = _dbContext.Products.Where(p => p.MaSanPhamKinhDoanh == maSanPhamKinhDoanh);

        if (excludeMaSanPham.HasValue)
        {
            query = query.Where(p => p.MaSanPham != excludeMaSanPham.Value);
        }

        return await query.AnyAsync();
    }
}

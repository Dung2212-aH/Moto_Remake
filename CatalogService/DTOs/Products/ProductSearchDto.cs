namespace CatalogService.DTOs.Products;

public class ProductSearchDto
{
    public string? Keyword { get; set; }
    public int? MaDanhMuc { get; set; }
    public int? MaHangXe { get; set; }
    public int? MaDongXe { get; set; }
    public int? MaShowroom { get; set; }
    public string? LoaiSanPham { get; set; }
    public decimal? GiaTu { get; set; }
    public decimal? GiaDen { get; set; }
    public bool? DangHoatDong { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

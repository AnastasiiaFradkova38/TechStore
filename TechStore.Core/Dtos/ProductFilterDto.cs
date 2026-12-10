namespace TechStore.Core.Dtos;

public class ProductFilterDto
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InStock { get; set; }

    // Можливі значення: "price_asc", "price_desc", "rating_desc", "newest"
    public string? SortBy { get; set; } = "newest";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
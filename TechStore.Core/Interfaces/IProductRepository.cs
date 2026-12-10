using TechStore.Core.Dtos;
using TechStore.Core.Models;

namespace TechStore.Core.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<PagedResultDto<Product>> GetFilteredAsync(ProductFilterDto filter);
    Task<bool> AddReviewAsync(string productId, Review review, double newAverageRating);
}
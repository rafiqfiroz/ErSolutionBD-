using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithDetailsAsync();
        Task<Product?> GetProductWithDetailsAsync(int id);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsByInstrumentAsync(int instrumentId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<PagedResultDto<Product>> GetPagedProductsAsync(ProductFilterDto filter);
        Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold = 10);
        Task<IEnumerable<Product>> GetExpiringProductsAsync(int daysThreshold = 30);
        Task<Dictionary<string, int>> GetStockSummaryByCategoryAsync();
        Task<decimal> GetTotalInventoryValueAsync();
    }
}
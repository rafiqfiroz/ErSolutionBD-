using ErSolutionBD.Application.DTOs;

namespace ErSolutionBD.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto createDto);
        Task<ProductDto> UpdateProductAsync(UpdateProductDto updateDto);
        Task<bool> DeleteProductAsync(int id);
        Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductDto>> GetProductsByInstrumentAsync(int instrumentId);
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
        Task<PagedResultDto<ProductDto>> GetPagedProductsAsync(ProductFilterDto filter);
        Task<ProductDto> UpdateStockAsync(UpdateStockDto updateDto);
        Task<IEnumerable<ProductDto>> GetLowStockProductsAsync();
        Task<IEnumerable<ProductDto>> GetExpiringProductsAsync();
        Task<InventoryStatsDto> GetInventoryStatsAsync();
        Task<BulkImportResultDto> BulkImportProductsAsync(BulkImportProductsDto importDto);
    }
}
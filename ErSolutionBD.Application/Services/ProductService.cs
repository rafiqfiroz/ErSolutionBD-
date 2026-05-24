using AutoMapper;
using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Application.Interfaces;
using ErSolutionBD.Application.Interfaces.Services;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _unitOfWork.Products.GetAllWithDetailsAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(id);
            return product != null ? _mapper.Map<ProductDto>(product) : null;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(createDto.CategoryId);
            if (category == null)
                throw new Exception($"Category with ID {createDto.CategoryId} not found");

            if (createDto.InstrumentId.HasValue)
            {
                var instrument = await _unitOfWork.Instruments.GetByIdAsync(createDto.InstrumentId.Value);
                if (instrument == null)
                    throw new Exception($"Instrument with ID {createDto.InstrumentId.Value} not found");
            }

            var product = _mapper.Map<Product>(createDto);
            product.CreatedAt = DateTime.UtcNow;
            product.Status = product.Quantity <= 0 ? "Out of Stock" : "Available";

            var created = await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(created);
        }

        public async Task<ProductDto> UpdateProductAsync(UpdateProductDto updateDto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(updateDto.Id);
            if (product == null)
                throw new Exception($"Product with ID {updateDto.Id} not found");

            _mapper.Map(updateDto, product);
            product.UpdatedAt = DateTime.UtcNow;
            product.Status = product.Quantity <= 0 ? "Out of Stock" :
                            product.Quantity <= product.MinimumStockLevel ? "Low Stock" : "Available";

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return false;

            await _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByInstrumentAsync(int instrumentId)
        {
            var products = await _unitOfWork.Products.GetProductsByInstrumentAsync(instrumentId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            var products = await _unitOfWork.Products.SearchProductsAsync(searchTerm);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<PagedResultDto<ProductDto>> GetPagedProductsAsync(ProductFilterDto filter)
        {
            var result = await _unitOfWork.Products.GetPagedProductsAsync(filter);
            return new PagedResultDto<ProductDto>
            {
                Items = _mapper.Map<List<ProductDto>>(result.Items),
                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            };
        }

        public async Task<ProductDto> UpdateStockAsync(UpdateStockDto updateDto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(updateDto.Id);
            if (product == null)
                throw new Exception($"Product with ID {updateDto.Id} not found");

            var newQuantity = product.Quantity + updateDto.QuantityChange;
            if (newQuantity < 0)
                throw new Exception($"Insufficient stock. Current stock: {product.Quantity}");

            product.Quantity = newQuantity;
            product.UpdatedAt = DateTime.UtcNow;
            product.Status = product.Quantity <= 0 ? "Out of Stock" :
                            product.Quantity <= product.MinimumStockLevel ? "Low Stock" : "Available";

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync()
        {
            var products = await _unitOfWork.Products.GetLowStockProductsAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetExpiringProductsAsync()
        {
            var products = await _unitOfWork.Products.GetExpiringProductsAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<InventoryStatsDto> GetInventoryStatsAsync()
        {
            var allProducts = await _unitOfWork.Products.GetAllWithDetailsAsync();
            var lowStockProducts = await _unitOfWork.Products.GetLowStockProductsAsync();
            var expiringProducts = await _unitOfWork.Products.GetExpiringProductsAsync();
            var stockByCategory = await _unitOfWork.Products.GetStockSummaryByCategoryAsync();
            var totalValue = await _unitOfWork.Products.GetTotalInventoryValueAsync();

            return new InventoryStatsDto
            {
                TotalProducts = allProducts.Count(),
                TotalCategories = allProducts.Select(p => p.CategoryId).Distinct().Count(),
                LowStockCount = lowStockProducts.Count(),
                OutOfStockCount = allProducts.Count(p => p.Quantity <= 0),
                ExpiringSoonCount = expiringProducts.Count(),
                TotalInventoryValue = totalValue,
                StockByCategory = stockByCategory,
                LowStockAlerts = _mapper.Map<List<ProductDto>>(lowStockProducts.Take(10)),
                TopSellingProducts = _mapper.Map<List<ProductDto>>(allProducts.OrderByDescending(p => p.Quantity).Take(10))
            };
        }

        public async Task<BulkImportResultDto> BulkImportProductsAsync(BulkImportProductsDto importDto)
        {
            var result = new BulkImportResultDto { TotalProcessed = importDto.Products.Count };

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                foreach (var productDto in importDto.Products)
                {
                    try
                    {
                        var category = await _unitOfWork.Categories.GetByIdAsync(productDto.CategoryId);
                        if (category == null)
                        {
                            result.FailedCount++;
                            result.Errors.Add($"Category ID {productDto.CategoryId} not found for product '{productDto.Name}'");
                            continue;
                        }

                        var product = _mapper.Map<Product>(productDto);
                        product.CreatedAt = DateTime.UtcNow;
                        product.Status = "Available";

                        await _unitOfWork.Products.AddAsync(product);
                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailedCount++;
                        result.Errors.Add($"Failed to import '{productDto.Name}': {ex.Message}");
                    }
                }

                await _unitOfWork.CompleteAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                result.FailedCount = importDto.Products.Count;
                result.SuccessCount = 0;
                result.Errors.Add($"Transaction failed: {ex.Message}");
            }

            return result;
        }
    }
}
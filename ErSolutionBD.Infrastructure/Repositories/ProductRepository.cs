using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Application.Interfaces.Repositories;
using ErSolutionBD.Domain.Entities;
using ErSolutionBD.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ErSolutionBD.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetProductWithDetailsAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByInstrumentAsync(int instrumentId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .Where(p => p.InstrumentId == instrumentId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .Where(p => p.Name.Contains(searchTerm) ||
                           (p.Model != null && p.Model.Contains(searchTerm)) ||
                           (p.Description != null && p.Description.Contains(searchTerm)) ||
                           (p.SerialNumber != null && p.SerialNumber.Contains(searchTerm)))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<PagedResultDto<Product>> GetPagedProductsAsync(ProductFilterDto filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(filter.SearchTerm) ||
                                        (p.Model != null && p.Model.Contains(filter.SearchTerm)) ||
                                        (p.Description != null && p.Description.Contains(filter.SearchTerm)));
            }

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

            if (filter.InstrumentId.HasValue)
                query = query.Where(p => p.InstrumentId == filter.InstrumentId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Status))
                query = query.Where(p => p.Status == filter.Status);

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            if (filter.LowStock == true)
                query = query.Where(p => p.Quantity <= p.MinimumStockLevel);

            if (filter.OutOfStock == true)
                query = query.Where(p => p.Quantity <= 0);

            if (!string.IsNullOrWhiteSpace(filter.Manufacturer))
                query = query.Where(p => p.Manufacturer == filter.Manufacturer);

            if (filter.FromDate.HasValue)
                query = query.Where(p => p.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(p => p.CreatedAt <= filter.ToDate.Value);

            // Get total count
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = filter.SortBy?.ToLower() switch
            {
                "name" => filter.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "price" => filter.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "quantity" => filter.SortDescending ? query.OrderByDescending(p => p.Quantity) : query.OrderBy(p => p.Quantity),
                "createdat" => filter.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name)
            };

            // Apply pagination
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResultDto<Product>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .Where(p => p.Quantity <= threshold)
                .OrderBy(p => p.Quantity)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetExpiringProductsAsync(int daysThreshold = 30)
        {
            var thresholdDate = DateTime.UtcNow.AddDays(daysThreshold);
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Instrument)
                .Where(p => p.ExpiryDate.HasValue && p.ExpiryDate.Value <= thresholdDate && p.ExpiryDate.Value >= DateTime.UtcNow)
                .OrderBy(p => p.ExpiryDate)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetStockSummaryByCategoryAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .GroupBy(p => p.Category!.Name)
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(p => p.Quantity) })
                .ToDictionaryAsync(x => x.Category, x => x.TotalStock);
        }

        public async Task<decimal> GetTotalInventoryValueAsync()
        {
            return await _context.Products.SumAsync(p => p.Price * p.Quantity);
        }
    }
}
namespace ErSolutionBD.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? InstrumentId { get; set; }
        public string? InstrumentName { get; set; }
        public string? Manufacturer { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public string? WarrantyInfo { get; set; }
        public string? Specifications { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int MinimumStockLevel { get; set; }
        public int MaximumStockLevel { get; set; }
        public string? Location { get; set; }
        public bool IsLowStock => Quantity <= MinimumStockLevel;
        public bool IsOutOfStock => Quantity <= 0;
    }

    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int? InstrumentId { get; set; }
        public string? Manufacturer { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public string? WarrantyInfo { get; set; }
        public string? Specifications { get; set; }
        public string? ImageUrl { get; set; }
        public int MinimumStockLevel { get; set; }
        public int MaximumStockLevel { get; set; }
        public string? Location { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int? InstrumentId { get; set; }
        public string? Manufacturer { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public string? WarrantyInfo { get; set; }
        public string? Specifications { get; set; }
        public string? ImageUrl { get; set; }
        public int MinimumStockLevel { get; set; }
        public int MaximumStockLevel { get; set; }
        public string? Location { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class UpdateStockDto
    {
        public int Id { get; set; }
        public int QuantityChange { get; set; }
        public string? Reason { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class ProductFilterDto
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int? InstrumentId { get; set; }
        public string? Status { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? LowStock { get; set; }
        public bool? OutOfStock { get; set; }
        public string? Manufacturer { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
    }

    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

    public class InventoryStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int ExpiringSoonCount { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public Dictionary<string, int> StockByCategory { get; set; } = new();
        public List<ProductDto> TopSellingProducts { get; set; } = new();
        public List<ProductDto> LowStockAlerts { get; set; } = new();
    }

    public class BulkImportProductsDto
    {
        public List<CreateProductDto> Products { get; set; } = new();
    }
}
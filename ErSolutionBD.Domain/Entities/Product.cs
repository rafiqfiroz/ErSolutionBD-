namespace ErSolutionBD.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int? InstrumentId { get; set; } // Optional: link to specific instrument
        public string? Manufacturer { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; } // Available, Out of Stock, Discontinued, Under Maintenance
        public string? WarrantyInfo { get; set; }
        public string? Specifications { get; set; }
        public string? ImageUrl { get; set; }

        // Navigation properties
        public virtual Category? Category { get; set; }
        public virtual Instrument? Instrument { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }

        // Stock management
        public int MinimumStockLevel { get; set; } = 0;
        public int MaximumStockLevel { get; set; } = 100;
        public string? Location { get; set; } // Storage location
    }
}
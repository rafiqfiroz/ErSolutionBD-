using Microsoft.EntityFrameworkCore;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<Product> Products { get; set; }  // ADD THIS

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // Instrument configuration
            modelBuilder.Entity<Instrument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.Name, e.Model }).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(300).IsRequired();
                entity.Property(e => e.Model).HasMaxLength(100);
                entity.Property(e => e.FullName).HasMaxLength(500);

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Instruments)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Product configuration - ADD THIS
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.SerialNumber).IsUnique();
                entity.Property(e => e.Name).HasMaxLength(300).IsRequired();
                entity.Property(e => e.Model).HasMaxLength(100);
                entity.Property(e => e.SerialNumber).HasMaxLength(100);
                entity.Property(e => e.Manufacturer).HasMaxLength(200);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Location).HasMaxLength(200);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.WarrantyInfo).HasMaxLength(500);

                entity.HasOne(e => e.Category)
                    .WithMany()
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Instrument)
                    .WithMany()
                    .HasForeignKey(e => e.InstrumentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed data (keep existing seeding)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Existing seed data for Categories and Instruments...
            // (keep your existing seed data here)

            // Add sample products
            var products = new List<Product>
            {
                new() {
                    Id = 1,
                    Name = "Chemistry Analyzer Pro",
                    CategoryId = 1,
                    InstrumentId = 1,
                    Price = 15000.00m,
                    Quantity = 5,
                    Status = "Available",
                    Manufacturer = "Roche Diagnostics",
                    MinimumStockLevel = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new() {
                    Id = 2,
                    Name = "Hematology Analyzer X100",
                    CategoryId = 3,
                    InstrumentId = 6,
                    Price = 25000.00m,
                    Quantity = 3,
                    Status = "Available",
                    Manufacturer = "Sysmex",
                    MinimumStockLevel = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new() {
                    Id = 3,
                    Name = "Electrolyte Analyzer Basic",
                    CategoryId = 4,
                    InstrumentId = 11,
                    Price = 5000.00m,
                    Quantity = 0,
                    Status = "Out of Stock",
                    Manufacturer = "Medica",
                    MinimumStockLevel = 3,
                    CreatedAt = DateTime.UtcNow
                }
            };
            modelBuilder.Entity<Product>().HasData(products);
        }
    }
}
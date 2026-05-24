namespace ErSolutionBD.Domain.Entities
{
    public class Instrument
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? FullName { get; set; }
        public int CategoryId { get; set; }

        // Navigation property
        public virtual Category? Category { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
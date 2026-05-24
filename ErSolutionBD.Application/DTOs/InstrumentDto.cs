namespace ErSolutionBD.Application.DTOs
{
    public class InstrumentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? FullName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateInstrumentDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? FullName { get; set; }
        public int CategoryId { get; set; }
    }

    public class UpdateInstrumentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? FullName { get; set; }
        public int CategoryId { get; set; }
    }

    public class BulkImportDto
    {
        public List<CreateInstrumentDto> Instruments { get; set; } = new();
    }

    public class BulkImportResultDto
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
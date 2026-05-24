using ErSolutionBD.Application.DTOs;

namespace ErSolutionBD.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createDto);
        Task<CategoryDto> UpdateCategoryAsync(UpdateCategoryDto updateDto);
        Task<bool> DeleteCategoryAsync(int id);
        Task<CategoryDto?> GetCategoryWithInstrumentsAsync(int id);
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }

    public class DashboardStatsDto
    {
        public int TotalCategories { get; set; }
        public int TotalInstruments { get; set; }
        public List<CategoryStatsDto> TopCategories { get; set; } = new();
        public List<InstrumentDto> RecentInstruments { get; set; } = new();
    }

    public class CategoryStatsDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int InstrumentCount { get; set; }
    }
}
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Interfaces.Repositories
{
    public interface IInstrumentRepository : IRepository<Instrument>
    {
        Task<IEnumerable<Instrument>> GetInstrumentsByCategoryAsync(int categoryId);
        Task<IEnumerable<Instrument>> GetAllWithCategoryAsync();  // Use this name
        Task<IEnumerable<Instrument>> GetInstrumentsWithCategoryAsync();  // Also add this for compatibility
        Task<IEnumerable<Instrument>> SearchInstrumentsAsync(string searchTerm);
        Task<IEnumerable<Instrument>> GetRecentInstrumentsAsync(int count);
    }
}
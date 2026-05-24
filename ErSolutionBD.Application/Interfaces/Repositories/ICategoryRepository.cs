using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Interfaces.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithInstrumentsAsync();
        Task<Category?> GetCategoryWithInstrumentsAsync(int id);
        Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);
    }
}
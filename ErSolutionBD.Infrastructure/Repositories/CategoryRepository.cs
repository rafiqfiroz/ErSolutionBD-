using ErSolutionBD.Application.Interfaces.Repositories;
using ErSolutionBD.Domain.Entities;
using ErSolutionBD.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ErSolutionBD.Infrastructure.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Category>> GetAllWithInstrumentsAsync()
        {
            return await _context.Categories
                .Include(c => c.Instruments)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryWithInstrumentsAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Instruments)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
        {
            return !await _context.Categories
                .AnyAsync(c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value));
        }
    }
}
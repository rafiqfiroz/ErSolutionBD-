using ErSolutionBD.Application.Interfaces.Repositories;
using ErSolutionBD.Domain.Entities;
using ErSolutionBD.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ErSolutionBD.Infrastructure.Repositories
{
    public class InstrumentRepository : Repository<Instrument>, IInstrumentRepository
    {
        public InstrumentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Instrument>> GetInstrumentsByCategoryAsync(int categoryId)
        {
            return await _context.Instruments
                .Include(i => i.Category)
                .Where(i => i.CategoryId == categoryId)
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Instrument>> GetAllWithCategoryAsync()
        {
            return await _context.Instruments
                .Include(i => i.Category)
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Instrument>> GetInstrumentsWithCategoryAsync()
        {
            return await GetAllWithCategoryAsync();  // Reuse the same method
        }

        public async Task<IEnumerable<Instrument>> SearchInstrumentsAsync(string searchTerm)
        {
            return await _context.Instruments
                .Include(i => i.Category)
                .Where(i => i.Name.Contains(searchTerm) ||
                           (i.Model != null && i.Model.Contains(searchTerm)) ||
                           (i.FullName != null && i.FullName.Contains(searchTerm)))
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Instrument>> GetRecentInstrumentsAsync(int count)
        {
            return await _context.Instruments
                .Include(i => i.Category)
                .OrderByDescending(i => i.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
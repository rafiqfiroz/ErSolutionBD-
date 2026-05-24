using ErSolutionBD.Application.DTOs;

namespace ErSolutionBD.Application.Interfaces.Services
{
    public interface IInstrumentService
    {
        Task<IEnumerable<InstrumentDto>> GetAllInstrumentsAsync();
        Task<InstrumentDto?> GetInstrumentByIdAsync(int id);
        Task<InstrumentDto> CreateInstrumentAsync(CreateInstrumentDto createDto);
        Task<InstrumentDto> UpdateInstrumentAsync(UpdateInstrumentDto updateDto);
        Task<bool> DeleteInstrumentAsync(int id);
        Task<IEnumerable<InstrumentDto>> GetInstrumentsByCategoryAsync(int categoryId);
        Task<IEnumerable<InstrumentDto>> SearchInstrumentsAsync(string searchTerm);
    }
}
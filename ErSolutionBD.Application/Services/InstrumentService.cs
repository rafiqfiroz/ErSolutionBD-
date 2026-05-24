using AutoMapper;
using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Application.Interfaces;
using ErSolutionBD.Application.Interfaces.Services;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Services
{
    public class InstrumentService : IInstrumentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InstrumentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InstrumentDto>> GetAllInstrumentsAsync()
        {
            var instruments = await _unitOfWork.Instruments.GetAllWithCategoryAsync();
            return _mapper.Map<IEnumerable<InstrumentDto>>(instruments);
        }

        public async Task<InstrumentDto?> GetInstrumentByIdAsync(int id)
        {
            var instrument = await _unitOfWork.Instruments.GetByIdAsync(id);
            return instrument != null ? _mapper.Map<InstrumentDto>(instrument) : null;
        }

        public async Task<InstrumentDto> CreateInstrumentAsync(CreateInstrumentDto createDto)
        {
            // Verify category exists
            var category = await _unitOfWork.Categories.GetByIdAsync(createDto.CategoryId);
            if (category == null)
                throw new Exception($"Category with ID {createDto.CategoryId} not found");

            var instrument = _mapper.Map<Instrument>(createDto);
            instrument.CreatedAt = DateTime.UtcNow;

            var created = await _unitOfWork.Instruments.AddAsync(instrument);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<InstrumentDto>(created);
        }

        public async Task<InstrumentDto> UpdateInstrumentAsync(UpdateInstrumentDto updateDto)
        {
            // Get existing instrument
            var instrument = await _unitOfWork.Instruments.GetByIdAsync(updateDto.Id);

            if (instrument == null)
                throw new Exception($"Instrument with ID {updateDto.Id} not found");

            // Verify new category exists if category is being changed
            if (instrument.CategoryId != updateDto.CategoryId)
            {
                var category = await _unitOfWork.Categories.GetByIdAsync(updateDto.CategoryId);
                if (category == null)
                    throw new Exception($"Category with ID {updateDto.CategoryId} not found");
            }

            // Update instrument properties
            _mapper.Map(updateDto, instrument);

            // Update timestamp
            instrument.UpdatedAt = DateTime.UtcNow;

            // Save changes
            await _unitOfWork.Instruments.UpdateAsync(instrument);
            await _unitOfWork.CompleteAsync();

            // Return updated instrument with category name
            var updatedInstrument = await _unitOfWork.Instruments.GetByIdAsync(instrument.Id);
            return _mapper.Map<InstrumentDto>(updatedInstrument);
        }

        public async Task<bool> DeleteInstrumentAsync(int id)
        {
            var instrument = await _unitOfWork.Instruments.GetByIdAsync(id);
            if (instrument == null) return false;

            await _unitOfWork.Instruments.DeleteAsync(instrument);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<InstrumentDto>> GetInstrumentsByCategoryAsync(int categoryId)
        {
            var instruments = await _unitOfWork.Instruments.GetInstrumentsByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<InstrumentDto>>(instruments);
        }

        public async Task<IEnumerable<InstrumentDto>> SearchInstrumentsAsync(string searchTerm)
        {
            var instruments = await _unitOfWork.Instruments.SearchInstrumentsAsync(searchTerm);
            return _mapper.Map<IEnumerable<InstrumentDto>>(instruments);
        }
    }
}
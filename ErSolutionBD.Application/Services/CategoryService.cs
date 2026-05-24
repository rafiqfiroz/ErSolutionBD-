using AutoMapper;
using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Application.Interfaces;
using ErSolutionBD.Application.Interfaces.Services;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllWithInstrumentsAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            return category != null ? _mapper.Map<CategoryDto>(category) : null;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createDto)
        {
            var category = _mapper.Map<Category>(createDto);
            category.CreatedAt = DateTime.UtcNow;

            var created = await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CategoryDto>(created);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(UpdateCategoryDto updateDto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(updateDto.Id);
            if (category == null)
                throw new Exception($"Category with ID {updateDto.Id} not found");

            _mapper.Map(updateDto, category);
            category.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null) return false;

            await _unitOfWork.Categories.DeleteAsync(category);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<CategoryDto?> GetCategoryWithInstrumentsAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetCategoryWithInstrumentsAsync(id);
            return category != null ? _mapper.Map<CategoryDto>(category) : null;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllWithInstrumentsAsync();
            var instruments = await _unitOfWork.Instruments.GetAllWithCategoryAsync();

            return new DashboardStatsDto
            {
                TotalCategories = categories.Count(),
                TotalInstruments = instruments.Count(),
                TopCategories = categories
                    .OrderByDescending(c => c.Instruments.Count)
                    .Take(5)
                    .Select(c => new CategoryStatsDto
                    {
                        CategoryName = c.Name,
                        InstrumentCount = c.Instruments.Count
                    }).ToList(),
                RecentInstruments = _mapper.Map<List<InstrumentDto>>(instruments.Take(10))
            };
        }
    }
}
using AutoMapper;
using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Domain.Entities;

namespace ErSolutionBD.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.InstrumentCount,
                    opt => opt.MapFrom(src => src.Instruments.Count));
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Instrument mappings
            CreateMap<Instrument, InstrumentDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
            CreateMap<CreateInstrumentDto, Instrument>();
            CreateMap<UpdateInstrumentDto, Instrument>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Product mappings - ADD THIS
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.InstrumentName,
                    opt => opt.MapFrom(src => src.Instrument != null ? src.Instrument.Name : null));
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
using AutoMapper;
using StayholmAirbnb.Dtos.CategoryDtos;
using StayholmAirbnb.Entities;

namespace StayholmAirbnb.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();
        }
    }
}

using AutoMapper;
using StoreHouseAI.Core.DTOs;

namespace StoreHouseAI.Service.Mappings
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            // Add all other mappings here
        }
    }
}

using AutoMapper;
using EcommerceSystem.BLL;
using EcommerceSystem.DAL;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EcommerceSystem.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> DTO
            CreateMap<Product, ProductEditDTO>();

            // DTO -> Entity (for create/update)
            CreateMap<ProductEditDTO, Product>();
        }
    }

}
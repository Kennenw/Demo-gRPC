using AutoMapper;
using E_co.ProductService.Entities;

namespace E_co.ProductService.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {
            CreateMap<Product, ProductDBDTO>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages))
                .ForMember(dest => dest.ProductVariants, opt => opt.MapFrom(src => src.ProductVariants))
                .ForMember(dest => dest.Ratings, opt => opt.MapFrom(src => src.Ratings))
                .ForMember(dest => dest.Shop, opt => opt.MapFrom(src => src.Shop))
                .PreserveReferences();

            CreateMap<ProductImage, ProductImageDBDTO>();
            CreateMap<ProductVariant, ProductVariantDBDTO>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));
            CreateMap<Rating, RatingDBDTO>();
            CreateMap<Shop, ShopDBDTO>();
        }
    }
}

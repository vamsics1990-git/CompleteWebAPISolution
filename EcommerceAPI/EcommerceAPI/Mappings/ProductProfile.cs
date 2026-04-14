using AutoMapper;
using EcommerceAPI.Models;
using SharedDTOs;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponseDTO>();
        CreateMap<CreateProductDTO, Product>();
    }
}
using AutoMapper;
using PoultryFarmAPI.Application.Dtos;
using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Application.Mappers
{
    public class AppAutoMapperConfig : Profile
    {
        public AppAutoMapperConfig() 
        {
            CreateMap<StaffDto, Staff>().ReverseMap();
            CreateMap<CattleDto, Cattle>().ReverseMap();
            CreateMap<MilkProductionDto, MilkProduction>().ReverseMap();
            CreateMap<ExpensesDto, Expenses>().ReverseMap();
            CreateMap<MilkSaleDto, MilkSale>().ReverseMap();
        }
    }
}

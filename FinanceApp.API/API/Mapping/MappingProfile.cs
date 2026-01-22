using AutoMapper;
using FinanceApp.API.Domain.Entities;
using FinanceApp.API.API.DTOs;

namespace FinanceApp.API.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Companies, CompanyDTO>().ReverseMap();
            CreateMap<FinancialMovements, FinancialMovementDTO>().ReverseMap();
        }
    }
}
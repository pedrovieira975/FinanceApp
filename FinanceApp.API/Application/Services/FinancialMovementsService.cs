using FinanceApp.API.Domain.Repositories;
using FinanceApp.API.API.DTOs;
using FinanceApp.API.Domain.Entities;
using AutoMapper;

namespace FinanceApp.API.Application.Services
{
    public class FinancialMovementsService
    {
        private readonly IFinancialMovementRepository _repository;

        private readonly IMapper _mapper;

        public FinancialMovementsService(IFinancialMovementRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<FinancialMovementDTO>> GetAllFinancialMovementsAsync()
        {
            var movements = await _repository.GetAllFinancialMovementsAsync();
            return _mapper.Map<List<FinancialMovementDTO>>(movements);
        }

        public async Task<FinancialMovementDTO?> GetFinancialMovementsByCompanyNifAsync(int companyNif)
        {
            var movement = await _repository.GetAllFinancialMovementsByAsync(companyNif);
            return movement == null ? null : _mapper.Map<FinancialMovementDTO>(movement);
        }

        public async Task<FinancialMovementDTO> AddFinancialMovementAsync(FinancialMovementDTO dto)
        {
            var entity = _mapper.Map<FinancialMovements>(dto);
            await _repository.AddFinancialMovementAsync(entity);
            return _mapper.Map<FinancialMovementDTO>(entity);
        }
    }
}
using FinanceApp.API.Domain.Entities;
using FinanceApp.API.API.DTOs;
using FinanceApp.API.Domain.Repositories;
using AutoMapper;

namespace FinanceApp.API.Application.Services
{
    public class CompaniesService
    {
        private readonly ICompanyRepository _repository;

        private readonly IMapper _mapper;

        public CompaniesService(ICompanyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CompanyDTO>> GetAllCompaniesAsync()
        {
            var companies = await _repository.GetAllCompaniesAsync();
            return _mapper.Map<List<CompanyDTO>>(companies);
        }

        public async Task<CompanyDTO?> GetCompanyByIdAsync(int nif)
        {
            var company = await _repository.GetCompanyByNifAsync(nif);
            return company == null ? null : _mapper.Map<CompanyDTO>(company);
        }

        public async Task<CompanyDTO> AddCompanyAsync(CompanyDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Company name cannot be empty.");

            if (dto.Nif < 100000000 || dto.Nif > 999999999)
                throw new ArgumentException("NIF must have exactly 9 digits.");

            if (await _repository.CompanyExistsAsync(dto.Nif))
                throw new InvalidOperationException("A company with the same NIF already exists.");

            var company = _mapper.Map<Companies>(dto);

            await _repository.AddCompanyAsync(company);

            return _mapper.Map<CompanyDTO>(company);
        }
    }
}
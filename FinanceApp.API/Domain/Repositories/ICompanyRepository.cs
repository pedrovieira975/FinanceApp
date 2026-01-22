using FinanceApp.API.Domain.Entities;

namespace FinanceApp.API.Domain.Repositories
{
    public interface ICompanyRepository
    {
        Task<List<Companies>> GetAllCompaniesAsync();
        Task<Companies?> GetCompanyByNifAsync(int nif);
        Task<bool> CompanyExistsAsync(int nif);
        Task AddCompanyAsync(Companies company);
    }
}
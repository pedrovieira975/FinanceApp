using FinanceApp.API.Domain.Entities;
using FinanceApp.API.Infrastruture.Data;
using FinanceApp.API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.API.Infrastruture.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _context;

        public CompanyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Companies>> GetAllCompaniesAsync()
        {
            return await _context.Companies.ToListAsync();
        }

        public async Task<Companies?> GetCompanyByNifAsync(int nif)
        {
            return await _context.Companies.FirstOrDefaultAsync(c => c.Nif == nif);
        }

        public async Task<bool> CompanyExistsAsync(int nif)
        {
            return await _context.Companies.AnyAsync(c => c.Nif == nif);
        }

        public async Task AddCompanyAsync(Companies company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
        }
    }
}
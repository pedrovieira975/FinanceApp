using FinanceApp.API.Domain.Entities;
using FinanceApp.API.Infrastruture.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.API.Domain.Repositories
{

    public class FinancialMovementRepository : IFinancialMovementRepository
    {    
        private readonly AppDbContext _context;

        public FinancialMovementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FinancialMovements>> GetAllFinancialMovementsAsync()
        {
            return await _context.FinancialMovements.ToListAsync();
        }

        public async Task<FinancialMovements?> GetAllFinancialMovementsByAsync(int companyNif)
        {
            return await _context.FinancialMovements.FirstOrDefaultAsync(fm => fm.CompanyNif == companyNif);
        }

        public async Task AddFinancialMovementAsync(FinancialMovements financialMovement)
        {
            await _context.FinancialMovements.AddAsync(financialMovement);
            await _context.SaveChangesAsync();
        }
    }
}
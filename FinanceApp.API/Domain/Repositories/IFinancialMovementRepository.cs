using FinanceApp.API.Domain.Entities;

namespace FinanceApp.API.Domain.Repositories
{
    public interface IFinancialMovementRepository
    {
        Task<List<FinancialMovements>> GetAllFinancialMovementsAsync();
        Task<FinancialMovements?> GetAllFinancialMovementsByAsync(int companyNif);
        Task AddFinancialMovementAsync(FinancialMovements financialMovement);
    }
}
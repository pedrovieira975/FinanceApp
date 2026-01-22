namespace FinanceApp.API.Domain.Entities
{
    public class FinancialMovements : AuditableEntity
    {
        public int Id { get; set; }
        public required decimal Value { get; set; }
        public required DateTime Date { get; set; }
        public required bool Entrance { get; set; }
        public required int CompanyNif { get; set; }
        public Companies? Company { get; set; }
    }
}
namespace FinanceApp.API.Domain.Entities
{
    public class Companies : AuditableEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int Nif { get; set; }
        public List<FinancialMovements>? FinancialMovements { get; set; } = [];
    }
}
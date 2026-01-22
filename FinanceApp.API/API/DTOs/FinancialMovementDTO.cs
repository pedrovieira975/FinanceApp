namespace FinanceApp.API.API.DTOs
{
    public class FinancialMovementDTO
    {
        public decimal Value { get; set; }
        public DateTime Date { get; set; }
        public bool Entrance { get; set; }
        public int CompanyNif { get; set; }
    }
}
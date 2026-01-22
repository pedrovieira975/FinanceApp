namespace FinanceApp.API.API.DTOs
{
    public class CompanyDTO
    {
        public required string Name { get; set; } = null!;
        public required int Nif { get; set; }
    }
}
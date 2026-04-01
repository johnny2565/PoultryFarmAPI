
namespace PoultryFarmAPI.Application.Dtos
{
    public class ExpensesDto
    {
        public DateOnly Date { get; set; }
        public string Category { get; set; }   //(Feed, Vet, Equipment)
        public double Amount { get; set; }
        public string Description { get; set; }
    }
}

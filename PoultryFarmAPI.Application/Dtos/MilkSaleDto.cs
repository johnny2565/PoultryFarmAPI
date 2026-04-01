namespace PoultryFarmAPI.Application.Dtos
{
    public class MilkSaleDto
    {
        public DateOnly Date { get; set; }
        public double QuantityLitres { get; set; }
        public double PricePerLitre { get; set; }
        public double TotalAmount { get; set; }
        public string CustomerName { get; set; }
    }
}

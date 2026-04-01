namespace PoultryFarmAPI.Domain.Entities
{
    public class MilkSale : BaseEntity
    {
        public DateOnly Date { get; set; }
        public double QuantityLitres { get; set; }
        public double PricePerLitre { get; set; }
        public double TotalAmount { get; set; }
        public string CustomerName { get; set; } 
    }
}

namespace PoultryFarmAPI.Domain.Entities
{
    public class MilkProduction : BaseEntity
    {
        public int CowId { get; set; }
        public Cattle Cattle { get; set; }
        public DateOnly Date { get; set; }
        public double MorningMilk { get; set; }
        public double EveningMilk { get; set; }
        public double TotalMilk { get; set; }
        public string RecordedBy { get; set; }
    }
}

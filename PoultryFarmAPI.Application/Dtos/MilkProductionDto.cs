using PoultryFarmAPI.Domain.Entities;

namespace PoultryFarmAPI.Application.Dtos
{
    public class MilkProductionDto
    {
        public int CowId { get; set; }
        public double MorningMilk { get; set; }
        public double EveningMilk { get; set; }
        public double TotalMilk { get; set; }
        public string RecordedBy { get; set; }
    }
}

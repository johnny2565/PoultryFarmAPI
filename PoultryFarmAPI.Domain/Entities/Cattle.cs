namespace PoultryFarmAPI.Domain.Entities
{
    public class Cattle : BaseEntity
    {
        public string TagNumber { get; set; }
        public string Breed { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string LactationStatus { get; set; }
        public string HealthStatus { get; set; }
        public Guid FarmId { get; set; }
        public IEnumerable<MilkProduction> Productions { get; set; } 
        
    }
}

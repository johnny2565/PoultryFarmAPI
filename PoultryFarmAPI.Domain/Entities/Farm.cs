namespace PoultryFarmAPI.Domain.Entities
{
    public class Farm : BaseEntity 
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public string OwnerName { get; set; }
        public Guid FarmId { get; set; } 
       
    }
}

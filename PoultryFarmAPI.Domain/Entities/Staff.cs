using System.Data;

namespace PoultryFarmAPI.Domain.Entities
{
    public class Staff : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public double Salary { get; set; }
        public Guid FarmId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoultryFarmAPI.Application.Dtos
{
    public class StaffDto
    {
       
        public required string Name { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
        public required string Role { get; set; }
        public required string Phone { get; set; }
        public double Salary { get; set; }
    }
}

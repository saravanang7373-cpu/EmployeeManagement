using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMRespository.Models
{
    public class Employee
    {
        [Key]
        public Guid ID { get; set; }
        [Required]
        public required string Name { get; set; }
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        public required string Department { get; set; }
        public DateTime DateofJoining { get; set; }

    }
}

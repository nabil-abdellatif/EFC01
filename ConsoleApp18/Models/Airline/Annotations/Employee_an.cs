using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.Airline.Annotations
{
    public class Employee_an
    {

        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        public DateTime Birthday { get; set; }

        public string Gender { get; set; }

        public string Position { get; set; }

        public string Qualifications { get; set; }
    }
}

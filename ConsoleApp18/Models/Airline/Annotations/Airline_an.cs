using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.Airline.Annotations
{
    public class Airline_an
    {
        [Key]
        public int AirlineId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public string Address { get; set; }

        [MaxLength(50)]
        public string ContactPerson { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }
    }
}

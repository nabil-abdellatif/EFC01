using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.Airline.Annotations
{
    public class Aircraft_an
    {

        [Key]
        public int AircraftId { get; set; }

        public int Capacity { get; set; }

        [Required]
        public string Model { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.Airline.Annotations
{
    public class Route_an
    {

        [Key]
        public int RouteId { get; set; }

        public string Origin { get; set; }
        public string Destination { get; set; }

        public double Distance { get; set; }

        public string Classification { get; set; }
    }
}

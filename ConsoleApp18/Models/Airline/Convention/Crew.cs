using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.Airline.Convention
{
    public class Crew
    {
        public int CrewId { get; set; }
        public string MajorPilot { get; set; }
        public string AssistantPilot { get; set; }
        public string Hostess1 { get; set; }
        public string Hostess2 { get; set; }
    }
}

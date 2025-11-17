using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Convention
{
    public class Instructor
    {
        public int InsId { get; set; }
        public string InsName { get; set; }
        public decimal InsSalary { get; set; }
        public decimal InsHourRate { get; set; }
        public decimal InsBonus { get; set; }
        public string InsAddress { get; set; }
        public DateTime HiringDate { get; set; }
    }
}

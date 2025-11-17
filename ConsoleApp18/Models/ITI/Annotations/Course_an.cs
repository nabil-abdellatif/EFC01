using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Annotations
{
    public class Course_an
    {

        [Key]
        public int CrsId { get; set; }

        public string CrsName { get; set; }
        public int CrsDuration { get; set; }
        public string CrsDescription { get; set; }
    }
}

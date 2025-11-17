using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Annotations
{
    public class Student_an
    {
        [Key]
        public int StId { get; set; }

        [Required] public string Fname { get; set; }
        [Required] public string Lname { get; set; }

        public int Age { get; set; }
        public string Address
        {
            get; set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Annotations
{
    public class Department_an
    {

        [Key]
        public int DeptId { get; set; }

        [Required]
        public string DeptName { get; set; }
    }
}

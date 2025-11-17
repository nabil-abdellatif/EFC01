using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Annotations
{
    public class Topic_an
    {
        [Key]
        public int TopId { get; set; }
        public string TopName { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC01.Models.ITI.Annotations
{
    public class InstructorCourse_an
    {

        [Key]
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int InstructorId { get; set; }
        public double Evaluation { get; set; }
    }
}

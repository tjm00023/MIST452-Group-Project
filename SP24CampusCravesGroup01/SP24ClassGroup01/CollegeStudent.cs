using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class CollegeStudent
    {
        [Required]
        public DateOnly DoB {  get; set; }

        public CollegeStudent(DateOnly dob)
        {
            this.DoB = dob;
        }

        public CollegeStudent()
        {
            
        }
    }
}

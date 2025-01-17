using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class College
    {
        [Key]
        public int CollegeID { get; set; }
        [Required]
        public string CollegeName { get; set; }
        [Required]
        public string CollegeColors { get; set; }

        //Lists
        public List<Event> Events { get; set; } = new List<Event>();

        public College(string collegeName, string collegeColors)
        {
            this.CollegeName = collegeName;
            this.CollegeColors = collegeColors;
            this.Events = new List<Event>();
        }

        public College()
        {
            
        }
    }
}

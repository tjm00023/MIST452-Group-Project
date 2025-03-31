using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
        public string PrimaryColor { get; set; }
        [Required]
        public string SecondaryColor { get; set; }

        public string? TertiaryColor { get; set; }

        //Address Foreign Key
        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        //Lists
        public List<Event> Events { get; set; } = new List<Event>();
        public List<CollegeStudent> CollegeStudents { get; set; } = new List<CollegeStudent>();

        public List<CollegeAdmin> CollegeAdmins { get; set; } = new List<CollegeAdmin>();

        public College(string collegeName, string primaryColor, string secondaryColor, int aID)
        {
            this.CollegeName = collegeName;
            this.PrimaryColor = primaryColor;
            this.SecondaryColor = secondaryColor;
            this.AID = aID;
        }

        public College()
        {
            
        }
    }
}

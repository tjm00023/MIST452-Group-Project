using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class CollegeAdmin : AppUser
    {
        [Required]
        public int CollegeID { get; set; }
        [ForeignKey(nameof(CollegeID))]
        public College College { get; set; }

        public CollegeAdmin(int CollegeID, string firstName, string lastName, string phoneNumber, string emailAddress, string password)
            : base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            this.CollegeID = CollegeID;
        }

        public CollegeAdmin()
        {

        }
    }
}

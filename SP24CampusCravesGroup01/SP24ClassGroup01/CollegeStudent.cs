using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class CollegeStudent : AppUser
    {
        [Required]
        public DateOnly DoB {  get; set; }

        public CollegeStudent(DateOnly dob, string firstName, string lastName, string phoneNumber, string emailAddress, string password) :
            base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            this.DoB = dob;
        }

        public CollegeStudent()
        {
            
        }
    }
}

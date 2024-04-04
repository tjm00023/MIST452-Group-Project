using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class CollegeStudent : AppUser
    {
        [Required]
        public DateOnly DoB {  get; set; }

        //Foreign Key
        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        public CollegeStudent(DateOnly dob,int aID, string firstName, string lastName, string phoneNumber, string emailAddress, string password) :
            base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            this.DoB = dob;
            this.AID = aID;
        }

        public CollegeStudent()
        {
            
        }
    }
}

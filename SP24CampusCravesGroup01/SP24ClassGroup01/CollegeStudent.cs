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

        public List<Review> Reviews { get; set; } = new List<Review>();
        //Foreign Key
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        //Foreign Key
        public int CollegeID { get; set; }
        [ForeignKey(nameof(CollegeID))]
        public College College { get; set; }

        public List<PromoRedemption> PromoRedemptions { get; set; } = new List<PromoRedemption>();

        public List<Review> Reviews { get; set; } = new List<Review>();

        public List<Order> Orders { get; set; } = new List<Order>();

        public CollegeStudent(DateOnly dob,int aID, string firstName, string lastName, string phoneNumber, string emailAddress, string password, int collegeID) :
            base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            this.DoB = dob;
            this.AID = aID;
            this.CollegeID = collegeID;
        }

        public CollegeStudent()
        {
            
        }
    }
}

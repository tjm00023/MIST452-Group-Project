using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class BusinessAdmin : AppUser
    {

        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }



        public BusinessAdmin(int businessID, string firstName, string lastName, string phoneNumber, string emailAddress, string password)
            : base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            this.BusinessID = businessID;
        }

        public BusinessAdmin()
        {
            
        }
    }
}

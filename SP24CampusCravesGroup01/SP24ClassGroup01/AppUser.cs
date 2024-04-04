using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class AppUser : identityUser 
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }        

        public string FullName
        {
            get
            {
                return this.FirstName + " " + this.LastName;    
            }
        }
        [Required
        [Datatype(DataType.PhoneNumber)]
        public string PhoneNumber { get; set }
        [Required]


        public AppUser(string firstName, string lastName, string phoneNumber, string emailAddress, string password)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.PhoneNumber = phoneNumber;

            this.EmailAddress = emailAddress;
            this.UserName = emailAddress;
            this.PasswordHash = hasher HashPassword(this.password) ;
            this.SecurityStamp = Guid.NewGuid().ToString() ;    
      
        }
        public AppUser()
        {

        }
    }
}

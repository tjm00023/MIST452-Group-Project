using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class BusinessAdmin : AppUser
    {
        public BusinessAdmin(string firstName, string lastName, string phoneNumber, string emailAddress, string password)
        {
            this.LastName = lastName;
            this.FirstName = firstName;
            this.PhoneNumber = phoneNumber;
            this.Email = emailAddress;
            this.PasswordHash = password;
        }

        public BusinessAdmin()
        {
            
        }
    }
}

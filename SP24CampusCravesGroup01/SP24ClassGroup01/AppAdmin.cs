using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class AppAdmin : AppUser
    {

        public List<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
        public AppAdmin(string firstName, string lastName, string phoneNumber, string emailAddress, string password) : base(firstName, lastName, phoneNumber, emailAddress, password)
        {
            
        }

        public AppAdmin()
        {
            
        }
    }
}

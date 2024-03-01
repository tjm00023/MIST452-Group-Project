using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Business
    {
        [Key] 
        public int BusinessID { get; set; }

        [Required]
        public string BusinessName { get; set; }

        public Business(string businessName)
        {
            this.BusinessName = businessName;
        }
        public Business()
        {
            
        }
    }
}

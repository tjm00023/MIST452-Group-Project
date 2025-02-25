using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
        //[Required]
        //public string PNumber { get; set; }

        //Lists
        public List<Menu> Menus { get; set; } = new List<Menu>();
        
        public List<BusinessSchedule> BusinessSchedules { get; set; } = new List<BusinessSchedule>();
        
        public List<BusinessAdmin> BusinessAdmins { get; set; } = new List<BusinessAdmin>();

        public List<Promotion> Promotions { get; set; } = new List<Promotion>();
        public List<Review> Reviews { get; set; } = new List<Review>();

        //Address Foreign Key
        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        //Event Foreign Key
        public int? EventID { get; set; }
        [ForeignKey(nameof(EventID))]
        public Event? Event { get; set; }

        public Business(string businessName, /*string phoneNumber,*/ int aID, int? eventID = null)
        {
            this.BusinessName = businessName;
            //this.PNumber = phoneNumber;
            this.AID = aID;
            this.EventID = eventID;
        }
        public Business()
        {

        }

    }
}

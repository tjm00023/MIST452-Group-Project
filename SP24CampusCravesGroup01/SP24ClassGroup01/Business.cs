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
        [Required]
        public string PhoneNumber { get; set; }

        [NotMapped]
        public List<Menu> Menus { get; set; } = new List<Menu>();

        [NotMapped]
        public List<BusinessSchedule> BusinessSchedules { get; set; } = new List<BusinessSchedule>();
        [NotMapped]
        public List<BusinessAdmin> BusinessAdmins { get; set; } = new List<BusinessAdmin>();
        //Foreign Key
        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        public Business(string businessName, int aID, string phoneNumber)
        {
            this.BusinessName = businessName;
            this.AID = aID;
            this.PhoneNumber = phoneNumber;
            this.Menus = new List<Menu>();
            this.BusinessSchedules = new List<BusinessSchedule>();
            this.BusinessAdmins = new List<BusinessAdmin>();
            PhoneNumber = phoneNumber;
        }
        public Business()
        {

        }

    }
}

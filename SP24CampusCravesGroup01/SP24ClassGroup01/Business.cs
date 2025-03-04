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

        [Required]
        [DataType(DataType.PhoneNumber)]
        public string BusinessPhoneNumber { get; set; }

        [Required]
        public BusinessType TypeOfBusiness { get; set; }

        [Required]
        public CuisineType Cuisine { get; set; }

        //Lists
        public List<MenuItem> Menus { get; set; } = new List<MenuItem>();
        
        public List<Schedule> Schedules { get; set; } = new List<Schedule>();
        
        public List<BusinessAdmin> BusinessAdmins { get; set; } = new List<BusinessAdmin>();

        public List<Promotion> Promotions { get; set; } = new List<Promotion>();
        public List<Review> Reviews { get; set; } = new List<Review>();

        public List<Order> Orders { get; set; } = new List<Order>();

        public List<Review> Reviews { get; set; } = new List<Review>();

        public List<Event> Events { get; set; } = new List<Event>();

        //Address Foreign Key
        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        public Business(string businessName, string businessPhoneNumber, BusinessType businessType, CuisineType cuisine, int aID)
        {
            this.BusinessName = businessName;
            this.BusinessPhoneNumber = businessPhoneNumber;
            this.TypeOfBusiness = businessType;
            this.Cuisine = cuisine;
            this.AID = aID;
        }
        public Business()
        {

        }

        public enum BusinessType
        {
            Restaurant,
            Bar,
            Club
        }

        public enum CuisineType
        {
            Italian,
            Chinese,
            Indian,
            American,
            Mexican,
            Japanese,
            French,
            Mediterranean,
            Thai,
            Vietnamese,
            Korean,
            Spanish,
            MiddleEastern,
            Seafood
        }

    }
}

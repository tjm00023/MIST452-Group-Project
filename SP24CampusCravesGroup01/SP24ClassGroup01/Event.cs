using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }
        [Required]
        public string EventName { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        
        public string? EventDetails { get; set; }

        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        //College Foreign Key
        [Required]
        public int CollegeID { get; set; }
        [ForeignKey(nameof(CollegeID))]
        public College College { get; set; }

        [Required]
        public int AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        public Event(string eventName, DateTime startDate, DateTime endDate, int collegeID, int aID)
        {
            this.EventName = eventName;
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.CollegeID = collegeID;
            this.AID = aID;
        }

        public Event()
        {
            
        }
    }
}

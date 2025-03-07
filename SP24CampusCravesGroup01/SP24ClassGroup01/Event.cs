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
        public string EventDetails { get; set; }

        public int? BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        // College Foreign Key
        public int? CollegeID { get; set; }
        [ForeignKey(nameof(CollegeID))]
        public College College { get; set; }

        public int? AID { get; set; }
        [ForeignKey(nameof(AID))]
        public Address Address { get; set; }

        public List<Schedule> Schedules { get; set; } = new List<Schedule>();
        public List<Review> Reviews { get; set; } = new List<Review>();

        public Event(string eventName, string eventDetails)
        {
            this.EventName = eventName;
            this.EventDetails = eventDetails;
        }

        public Event()
        {
            
        }
    }
}

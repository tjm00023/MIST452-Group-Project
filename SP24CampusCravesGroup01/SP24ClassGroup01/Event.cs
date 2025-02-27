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
        
        public string? LocationDetails { get; set; }
        
        public string? EventDetails { get; set; }

        //Lists
        public List<Business> Businesses { get; set; } = new List<Business>();

        public List<EventSchedule> EventSchedules { get; set; } = new List<EventSchedule>();

        //College Foreign Key
        [Required]
        public int CollegeID { get; set; }
        [ForeignKey(nameof(CollegeID))]
        public College College { get; set; }

        public Event(string eventName, DateTime startDate, DateTime endDate, int collegeID)
        {
            //this.EventID = eventID;
            this.EventName = eventName;
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.Businesses = new List<Business>();
            this.CollegeID = collegeID;
        }

        public Event()
        {
            
        }
    }
}

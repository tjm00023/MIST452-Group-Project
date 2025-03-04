using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;


    namespace SP24ClassGroup01.ViewModel
    {
        public class EventViewModel
        {
            // Constructor: Sets default StartDate to today and EndDate to tomorrow
            public EventViewModel()
            {
                StartDate = DateTime.Now;
                EndDate = DateTime.Now.AddDays(1);
            }

            // Event Identifiers
            public int? EventID { get; set; }

            // Event Details
            [Required]
            public string EventName { get; set; }

            [Required]
            public DateTime StartDate { get; set; }

            [Required]
            public DateTime EndDate { get; set; }

            public string? LocationDetails { get; set; }
            public string? EventDetails { get; set; }

            // College Information
            
            public int CollegeID { get; set; }

            public string? CollegeName { get; set; } // Used for displaying college info

            // Business Information
            public List<Business> Businesses { get; set; } = new List<Business>();
            public string? BusinessName { get; set; } // Used for displaying business name
        
            public int BusinessID { get; set }

            // Event Schedule Details
            public List<EventSchedule> EventSchedules { get; set; } = new List<EventSchedule>();

            // Address Details
            public string? Street { get; set; }
            public string? City { get; set; }
            public string? State { get; set; }
            public string? Zip { get; set; }
            public string? Country { get; set; }
        }
    }

using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;
using System.ComponentModel.DataAnnotations;


    namespace SP24ClassGroup01.ViewModel
    {
        public class EventViewModel
        {
       
            
            // Event Identifiers
            public int? EventID { get; set; }

            // Event Details
            [Required]
            public string EventName { get; set; }

            public string? EventDetails { get; set; }

            // College Information
            
            public int? CollegeID { get; set; }

            public string? CollegeName { get; set; } 

            // Business Information
            public List<Business> Businesses { get; set; } = new List<Business>();
            public string? BusinessName { get; set; }
        
            public int BusinessID { get; set; }

        // Event Schedule Details
        public List<ScheduleViewModel> Schedules { get; set; } = new List<ScheduleViewModel>();



        public TimeSpan? StartDate { get; set; }
        public TimeSpan? EndDate { get; set; }

        //// Address Details
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Zip { get; set; }
        public string? Country { get; set; }

        public string? AddressName => $"{Street}, {City}, {State} {Zip} {Country}";
        public string? Address { get; set; }
       
    }
    }

using SP24ClassGroup01;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchEventViewModel
    {
        // Event Identifiers
        public int? EventID { get; set; }
        public string? EventName { get; set; } // Used for filtering by name
      

        // Event Date Filters (Default to today)
        public DateTime? StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; } = DateTime.Today;

        // College Filter
        public int CollegeID { get; set; }

        // Search Results
        public List<Event> SearchResult { get; set; } = new List<Event>();

        // List of associated businesses
        public List<Business> Businesses { get; set; } = new List<Business>();
        public string? EventDetails { get; set; }
        public string? AddressName { get;  set; }
        public List<ScheduleViewModel>? Schedules { get; set; } = new List<ScheduleViewModel>();
    }
}

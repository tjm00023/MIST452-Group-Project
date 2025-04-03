using SP24ClassGroup01;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchBusinessViewModel
    {
        public int? BusinessID { get; set; }
        public string? BusinessName { get; set; }
        public string? AddressName { get; set; }
        public string? PhoneNumber { get; set; }

        public List<Business> SearchResult { get; set; }
        public List<MenuItem> MenuItems { get; set; }
        public List<Schedule> Schedules { get; set; }
        public List<BusinessAdmin> BusinessAdmins { get; set; }

        public List<BusinessType> BusinessTypes { get; set; }
        public List<CuisineType> CuisineTypes { get; set; }


    }
}

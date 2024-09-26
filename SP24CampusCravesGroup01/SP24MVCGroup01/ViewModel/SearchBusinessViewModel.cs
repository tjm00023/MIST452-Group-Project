using SP24ClassGroup01;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchBusinessViewModel
    {
        public int? BusinessID { get; set; }
        public string? BusinessName { get; set; }
        public string? AddressName { get; set; }

        public List<Business> SearchResult { get; set; }
        public List<Menu> Menus { get; set; }
        public List<BusinessSchedule> BusinessSchedules { get; set; }
        public List<BusinessAdmin> BusinessAdmins { get; set; }

       
    }
}

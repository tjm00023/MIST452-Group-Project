using SP24ClassGroup01;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchCollegeViewModel
    {
        public int? CollegeID { get; set; }
        public string? CollegeName { get; set; }
        public string? AddressName { get; set; }

        public List<Business> SearchResult { get; set; }
        public List<Menu> Menus { get; set; }
        public List<BusinessSchedule> CollegeSchedules { get; set; }
        public List<BusinessAdmin> CollegeAdmins { get; set; }
    }
}

using SP24ClassGroup01;

namespace SP24MVCGroup01.ViewModel
{
    public class ReviewViewModel
    {
        public int? ReviewID { get; set; }
        public string Rating { get; set; }
        public string? ReviewMessage { get; set; }
        public DateTime? ReviewDateTime { get;  set; } = DateTime.Now;
        public Event? Event { get; set; }
        public Business? Business { get; set; }
        public CollegeStudent? CollegeStudent { get; set; }
    }
}

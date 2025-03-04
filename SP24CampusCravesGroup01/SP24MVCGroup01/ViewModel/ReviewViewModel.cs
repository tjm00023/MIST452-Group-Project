using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class ReviewViewModel
    {
        public int? ReviewID { get; set; }
        [Required]
        public string Rating { get; set; }
        public string? ReviewMessage { get; set; }
        public DateTime? ReviewDateTime { get;  set; } = DateTime.Now;
        public Event? Event { get; set; }
        public Business? Business { get; set; }
        public CollegeStudent? CollegeStudent { get; set; }
    }
}

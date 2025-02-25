using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchReviewViewModel
    {
        //Search Criteria
        //Inputs
        public string? Rating { get; set; }
        public string? ReviewMessage { get; set; }
        public DateTime? ReviewDateTime { get; set; }
        public  Event? Event { get; set; }
        public Business? Business { get; set; }
        public CollegeStudent? CollegeStudent { get; set; }
        //Result
        public List<Review> Reviews { get; set; }
    }
}

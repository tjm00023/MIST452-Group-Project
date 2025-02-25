using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations.Schema;

namespace SP24MVCGroup01.ViewModel
{
    public class SearchReviewViewModel
    {
        //Search Criteria
        //Inputs
        public ReviewRating? ReviewRating { get; set; }
        public int? EventID { get; set; }
        public int? BusinessID { get; set; }
        //Result
        public List<Review> SearchResult { get; set; }
    }
}

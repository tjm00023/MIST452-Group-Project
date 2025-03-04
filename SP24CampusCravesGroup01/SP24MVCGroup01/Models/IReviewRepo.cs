using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IReviewRepo
    {
        public List<Review> ListAllReviews();
        public int AddReview(Review review);
    }
}

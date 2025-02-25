using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;
namespace SP24MVCGroup01.Models
{
    public class ReviewRepo : IReviewRepo
    {
        private ApplicationDbContext database;

        public ReviewRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }
        public List<Review> ListAllReviews()
        {
            return this.database.Review.Include(r => r.Event).Include(r => r.Business).Include(r => r.CollegeStudent).ToList();
        }
        public int AddReview(Review review)
        {
            this.database.Review.Add(review);
            this.database.SaveChanges();
            return review.ReviewID;
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class ReviewController : Controller
    {
        private IReviewRepo iReviewRepo;
        public ReviewController(IReviewRepo reviewRepo)
        {
            this.iReviewRepo = reviewRepo;
        }

        public IActionResult ListAllReviews()
        {
            List<Review> reviews = this.iReviewRepo.ListAllReviews();
            return View(reviews);
        }

        public void CreateDropDownLists()
        {
            List<Review> reviews = this.iReviewRepo.ListAllReviews();
            ViewData["AllReviwes"] = new SelectList(reviews, "ReviewID", "Rating");
        }

        public IActionResult SearchReviews(SearchReviewViewModel viewModel)
        {
            CreateDropDownLists();
            //Get all reviews
            List<Review> reviews = this.iReviewRepo.ListAllReviews();
            //If user searches by rating
            if(viewModel.ReviewRating != null)
            {
                reviews = reviews.Where(r => r.ReviewRating == viewModel.ReviewRating).ToList();
            }
            //If user seaches by EventID
            if (viewModel.EventID != null)
            {
                reviews = reviews.Where(r =>r.EventID == viewModel.EventID).ToList();
            }
            //If user searches by businessID
            if (viewModel.BusinessID != null)
            {
                reviews = reviews.Where(r =>r.BusinessID == viewModel.BusinessID).ToList();
            }

            //return results to user
            viewModel.SearchResult = reviews.OrderBy(r => r.ReviewRating).ToList();
            return View(viewModel);
        }


        //[HttpGet]
        //[Authorize(Roles = "Administrator")]
        //public IActionResult AddReview(ReviewViewModel viewModel)
        //{
        //    ReviewViewModel viewModel = new ReviewViewModel();
        //    CreateDropDownLists();
        //    viewModel.ReviewDateTime = DateTime.Now;
        //    viewModel.ReviewMessage = "";
        //    return View(viewModel);
        //}
        //[HttpPost]
        //[Authorize(Roles = "Administrator")]
        //public IActionResult AddReveiw(ReviewViewModel viewModel)
        //{
        //    List<Review> existingReviews = this.iReviewRepo.ListAllReviews();
        //    //If Duplicate
        //    if(existingReviews.Where(r => r.ReviewID == viewModel.ReviewID.Value && r.ReviewMessage == viewModel.ReviewMessage.Value).Any())
        //    {
        //        ModelState.AddModelError("Duplicate", "This Reveiw appears to be a duplicate! There is already a review that says this. Review ID: "
        //            + existingReviews.Where(r => r.ReviewID == viewModel.ReviewID.Value && r.ReviewMessage == viewModel.ReviewMessage).FirstOrDefault().ReviewID);
        //    }

        //    return View(viewModel);
        //}


    }
}

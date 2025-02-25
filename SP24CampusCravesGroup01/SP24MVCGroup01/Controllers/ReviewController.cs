using Microsoft.AspNetCore.Mvc;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class ReviewController : Controller
    {
        [HttpGet]
        public IActionResult SearchReview()
        {
            SearchReviewViewModel viewModel = new SearchReviewViewModel();
            return View();
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class PromotionController : Controller
    {
        private IPromotionRepo iPromotionRepo;

        public PromotionController(IPromotionRepo promotionRepo)
        {
            this.iPromotionRepo = promotionRepo;
        }
        [HttpGet]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult AddPromotion()
        {
            PromotionViewModel viewModel = new PromotionViewModel();
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult AddPromotion(PromotionViewModel viewModel)
        {
            List<Promotion> existingPromotions = this.iPromotionRepo.ListAllPromotions();

            //PRECHECKS
            if (ModelState.IsValid)
            {
                //ADD
                //Create new object

                Promotion promotion = new Promotion(viewModel.PromoTitle, viewModel.PromoDetails, viewModel.BusinessID);

                //Save in the database
                int businessID = this.iPromotionRepo.AddPromotion(promotion);

                return RedirectToAction("Index");
            }
            else
            {
                //NOT ADD
                
                return View(viewModel);
            }
        }
    }
}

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
            //Added to remind about checking for existing Promotions
            List<Promotion> existingPromotions = this.iPromotionRepo.ListAllPromotions();

            //PRECHECKS
            if (ModelState.IsValid)
            {
                //ADD
                //Create new object

                Promotion promotion = new Promotion(viewModel.PromoTitle, viewModel.PromoDetails,
                                                    viewModel.PromoValue, viewModel.PromoUses,
                                                    viewModel.AvailableDate, viewModel.ExpireDate, viewModel.BusinessID);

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

        [HttpGet]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult EditPromotion(int promoID)
        {
            Promotion promotion = this.iPromotionRepo.FindPromotion(promoID);
            PromotionViewModel viewModel = new PromotionViewModel();

            viewModel.PromoID = promotion.PromoID;
            viewModel.PromoTitle = promotion.PromoTitle;
            viewModel.PromoDetails = promotion.PromoDetails;
            viewModel.PromoValue = promotion.PromoAmount;
            viewModel.PromoUses = promotion.PromoUses;
            viewModel.AvailableDate = promotion.AvailableDateTime;
            viewModel.ExpireDate = promotion.ExpirationDateTime;
            viewModel.ExpireDate = promotion.ExpirationDateTime;

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult EditPromotion(PromotionViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                //Find Existing Record
                Promotion promotion = this.iPromotionRepo.FindPromotion(viewModel.PromoID.Value);

                //Update values
                promotion.PromoTitle = viewModel.PromoTitle;
                promotion.PromoDetails = viewModel.PromoDetails;
                promotion.PromoAmount = viewModel.PromoValue;
                promotion.PromoUses = viewModel.PromoUses;
                promotion.AvailableDateTime = viewModel.AvailableDate;
                promotion.ExpirationDateTime = viewModel.ExpireDate;
                

                //Save Changes
                this.iPromotionRepo.EditPromotion(promotion);
                return RedirectToAction("Index");
            }
            else
            {
                return View(viewModel);
            }
        }

        [HttpGet]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult ConfirmDeletePromotion(int promotionID)
        {
            Promotion promotion = this.iPromotionRepo.FindPromotion(promotionID);
            PromotionViewModel viewModel = new PromotionViewModel();
            viewModel.PromoID = promotion.PromoID;
            viewModel.PromoTitle = promotion.PromoTitle;
            viewModel.PromoDetails = promotion.PromoDetails;
            viewModel.BusinessID = promotion.BusinessID;
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "BusinessAdmin")]
        public IActionResult DeletePromotion(int promotionID)
        {
            Promotion promotion = this.iPromotionRepo.FindPromotion(promotionID);
            this.iPromotionRepo.DeletePromotion(promotion);
            return RedirectToAction("Index");
        }
    }
}

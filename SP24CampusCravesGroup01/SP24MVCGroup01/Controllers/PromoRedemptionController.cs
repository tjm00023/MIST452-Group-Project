using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class PromoRedemptionController : Controller
    {
        private IPromoRedemptionRepo iPromoRedemptionRepo;
        private IAppUserRepo iAppUserRepo;

        public PromoRedemptionController(IPromoRedemptionRepo promoRedemptionRepo, IAppUserRepo appUserRepo)
        {
            this.iPromoRedemptionRepo = promoRedemptionRepo;
            this.iAppUserRepo = appUserRepo;
        }

        [HttpGet]
        [Authorize(Roles = "CollegeStudent")]
        public IActionResult ClaimPromotion(int promoID)
        {
            PromoRedemptionViewModel viewModel = new PromoRedemptionViewModel();
            viewModel.PromoID = promoID;
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "CollegeStudent")]
        public IActionResult ClaimPromotion(PromoRedemptionViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Get GUID for the current user
                viewModel.Id = this.iAppUserRepo.GetAppUserId();

                // Create PromoRedemption object
                PromoRedemption redemption = new PromoRedemption(viewModel.ExpirationDate, viewModel.Id, viewModel.PromoID.Value);

                // Process redemption
                this.iPromoRedemptionRepo.ClaimPromotion(redemption);

                // Redirect to the Index page after successful redemption
                return RedirectToAction("Index");
            }
            else
            {
                // Handle invalid model state
                return View(viewModel);
            }
        }
    }
}

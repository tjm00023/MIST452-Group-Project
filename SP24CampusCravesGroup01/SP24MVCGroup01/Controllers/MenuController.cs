using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Models.Controllers
{
    public class MenuController : Controller
    {
        private IMenuRepo iMenuRepo;
        private IBusinessRepo iBusinessRepo;

        public MenuController(IMenuRepo menuRepo, IBusinessRepo businessRepo)
        {
            this.iMenuRepo = menuRepo;
            this.iBusinessRepo = businessRepo;
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public IActionResult AddMenu(int businessId)
        {
            var business = iBusinessRepo.FindBusiness(businessId);

            MenuViewModel viewModel = new MenuViewModel
            {
                BusinessID = businessId,
                BusinessName = business.BusinessName
            };
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        public IActionResult AddMenu(MenuViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (viewModel.MenuImage != null && viewModel.MenuImage.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            viewModel.MenuImage.CopyTo(memoryStream);
                            Menu menu = new Menu(viewModel.MenuName, viewModel.BusinessID);
                            menu.MenuBytes = memoryStream.ToArray();

                            // Save in the database
                            int MenuID = this.iMenuRepo.AddMenu(menu);
                        }
                        
                        return RedirectToAction("ShowBusinessDetails", "Business" , new { businessID = viewModel.BusinessID });
                    }
                    else 
                    { 
                        return View(viewModel); 
                    }
                    
                }
                else
                {
                    return View(viewModel);
                }
            }
            catch (Exception ex)
            {
                return View(viewModel);
            }
        }

    }
}

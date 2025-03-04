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
                            MenuItem menu = new MenuItem(viewModel.MenuName, viewModel.BusinessID);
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

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult ConfirmDeleteMenu(int menuID)
        {
            //Find Existing Record
            MenuItem menu = this.iMenuRepo.FindMenu(menuID);

            MenuViewModel viewModel = new MenuViewModel();

            // Delete Menu ID, Menu name, Byte Aray and string 64
            viewModel.MenuName = menu.MenuName;
            viewModel.MenuBase64 = menu.MenuBase64;
            viewModel.BusinessID = menu.BusinessID;
            viewModel.MenuID = menuID;
            //viewModel.MenuImage = menu.;
            

            return View("DeleteMenu", viewModel);
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteMenu(int menuID)
        {

            //Find Existing Record
            MenuItem menu = this.iMenuRepo.FindMenu(menuID);

                this.iMenuRepo.DeleteMenu(menu);
                return RedirectToAction("ShowBusinessDetails", "Business", new {BusinessID = menu.BusinessID});
            
        }

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Models.Controllers
{
    public class MenuItemController : Controller
    {
        private IMenuItemRepo iMenuRepo;
        private IBusinessRepo iBusinessRepo;

        public MenuItemController(IMenuItemRepo menuRepo, IBusinessRepo businessRepo)
        {
            this.iMenuRepo = menuRepo;
            this.iBusinessRepo = businessRepo;
        }

        [HttpGet]
        //[Authorize(Roles = "Administrator")]
        public IActionResult AddMenuItem(int businessId)
        {
            Business business = iBusinessRepo.FindBusiness(businessId);

            MenuItemViewModel viewModel = new MenuItemViewModel();

            viewModel.BusinessID = businessId;
            viewModel.BusinessName = business.BusinessName;
        
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        public IActionResult AddMenuItem(MenuItemViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (viewModel.MenuItemImage != null && viewModel.MenuItemImage.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            viewModel.MenuItemImage.CopyTo(memoryStream);
                            MenuItem menuItem = new MenuItem(viewModel.MenuItemType, viewModel.MenuItemName, viewModel.Description, viewModel.Price, viewModel.BusinessID);
                            menuItem.MenuItemBytes = memoryStream.ToArray();

                            // Save in the database
                            int MenuID = this.iMenuRepo.AddMenuItem(menuItem);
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
        public IActionResult ConfirmDeleteMenuItem(int menuItemID)
        {
            //Find Existing Record
            MenuItem menuItem = this.iMenuRepo.FindMenuItem(menuItemID);

            MenuItemViewModel viewModel = new MenuItemViewModel();

            // Delete Menu ID, Menu name, Byte Aray and string 64
            viewModel.MenuItemName = menuItem.MenuItemName;
            viewModel.Description = menuItem.Description;
            viewModel.Price = menuItem.Price;
            viewModel.MenuItemType = menuItem.MenuItemType;
            viewModel.MenuItemBase64 = menuItem.MenuItemBase64;
            viewModel.BusinessID = menuItem.BusinessID;
            viewModel.MenuItemID = menuItemID;
            //viewModel.MenuImage = menu.;
            
            return View("DeleteMenu", viewModel);
        }

        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteMenuItem(int menuItemID)
        {
            //Find Existing Record
            MenuItem menuItem = this.iMenuRepo.FindMenuItem(menuItemID);

            this.iMenuRepo.DeleteMenuItem(menuItem);
            return RedirectToAction("ShowBusinessDetails", "Business", new {BusinessID = menuItem.BusinessID});
        }
    }
}

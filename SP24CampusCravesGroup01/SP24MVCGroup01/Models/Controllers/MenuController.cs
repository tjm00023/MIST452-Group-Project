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
            MenuViewModel viewModel = new MenuViewModel
            {
                BusinessID = businessId
            };
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        public async Task<IActionResult> AddMenu(MenuViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string menuBytes = null;

                    if (viewModel.MenuImage != null && viewModel.MenuImage.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await viewModel.MenuImage.CopyToAsync(memoryStream);
                            byte[] imageBytes = memoryStream.ToArray();
                            menuBytes = Convert.ToBase64String(imageBytes);
                        }
                    }

                    // Create new Menu object and set the properties
                    Menu menu = new Menu
                    {
                        MenuName = viewModel.MenuName,
                        MenuBytes = menuBytes,
                        BusinessID = viewModel.BusinessID
                    };

                    // Save in the database
                    int MenuID = this.iMenuRepo.AddMenu(menu);
                    return RedirectToAction("Index");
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

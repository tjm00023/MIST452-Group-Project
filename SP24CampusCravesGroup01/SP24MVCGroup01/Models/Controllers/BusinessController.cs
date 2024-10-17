using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System.Diagnostics.CodeAnalysis;

namespace SP24MVCGroup01.Controllers
{
    public class BusinessController : Controller
    {
        private IBusinessRepo iBusinessRepo;
        private IAddressRepo iAddressRepo;

        public BusinessController(IBusinessRepo businessRepo, IAddressRepo addressRepo)
        {
            this.iBusinessRepo = businessRepo;
            this.iAddressRepo = addressRepo;
        }

        [HttpGet]
        public IActionResult SearchBusinesses()
        {
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            CreateDropDownLists();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SearchBusinesses(SearchBusinessViewModel viewModel) //Search Inputes
        {
            CreateDropDownLists();

            //Get all businesses
            List<Business> businesses = this.iBusinessRepo.ListAllBusiness();
            //if user searches by businessID, filter result
            if (!String.IsNullOrEmpty(viewModel.BusinessName))
            {
                businesses = businesses.Where(b => b.BusinessName.ToLower().Contains(viewModel.BusinessName.Trim().ToLower())).ToList();
            }
            if (!String.IsNullOrEmpty(viewModel.AddressName))
            {
                businesses = businesses.Where(b => b.Address.AddressName.ToLower().Contains(viewModel.AddressName.Trim().ToLower())).ToList();
            }
            //return result to user
            viewModel.SearchResult = businesses;
            return View(viewModel);
        }

        public void CreateDropDownLists()
        {
            List<Business> businesses = this.iBusinessRepo.ListAllBusiness();

            ViewData["AllBusinesses"] = new SelectList(businesses, "BusinessID", "BusinessName");
        }

        //ADD BUSINESS
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddBusiness()
        {
            BusinessViewModel viewModel = new BusinessViewModel();
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddBusiness(BusinessViewModel viewModel)
        {
            List<Business> existingBusinesses = this.iBusinessRepo.ListAllBusiness();

            if (ModelState.IsValid)
            {
                string appUserID = this.iAppUserRepo.GetAppUserID();
                //ADD
                //Create new object
                Business business = new Business(viewModel.BusinessName.Value, viewModel.Menus.Value, 
                    viewModel.BusinessSchedules.Value, viewModel.BusinessAdmins.Value, viewModel.Address.Value);
                //Save in the database
                int businessID = this.iBusinessRepo.AddBusiness(business);
                return RedirectToAction("SearchBusiness");
            }
            else
            {
                //NOT ADD
                CreateDropDownLists();
                return View(viewModel);
            }
            }

            //EDIT BUSINESS
            [HttpGet]
            [Authorize(Roles = "Administrator")]
            public IActionResult EditBusiness(int businessID)

            {
                //Do I need a duplicate check based on businessID just like AddFlight???

                //Find Existing Record

                //I updated this to fix your errors (feel free to change it if needed) 
                Business business = this.iBusinessRepo.FindBusiness(businessID);
                SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
                CreateDropDownLists();
                viewModel.BusinessID = business.BusinessID;
                viewModel.BusinessName = business.BusinessName;
                viewModel.Menus = business.Menus;
                viewModel.BusinessSchedules = business.BusinessSchedules;
                viewModel.BusinessAdmins = business.BusinessAdmins;
                viewModel.AddressName = business.Address.AddressName;
                return View(viewModel);

                ////Based on the BusinessViewModel, should the lists be singular or plural here???

                //return View(viewModel);
            }

            [HttpPost]
            [Authorize(Roles = "Administrator")]

            //Rename to fix error (not sure what this edit is trying to do so you can copy some of the code from above and modify!)
            public IActionResult EditBusiness(BusinessViewModel viewModel)
            {
                List<Business> existingBusinesses = this.iBusinessRepo.ListAllBusiness();
                
                if (ModelState.IsValid)
                {
                    //Find Existing Record
                    Business business = this.iBusinessRepo.FindBusiness(viewModel.BusinessID.Value);

                    //Update Values
                    business.BusinessID = viewModel.BusinessID.Value;
                    business.BusinessName = viewModel.BusinessName.Value;
                    business.Menu = viewModel.Menu.Value;
                    business.BusinessSchedule = viewModel.BusinessSchedule.Value;
                    business.BusinessAdmin = viewModel.BusinessAdmin.Value;
                    business.Address = viewModel.Address.Value;

                    //Save Changes
                    this.iBusinessRepo.EditBusiness(business);
                    return RedirectToAction("SearchBusinesses");
                }
                else
                {
                    CreateDropDownLists();
                    return View(viewModel);
                }
            }
        }
    }
}
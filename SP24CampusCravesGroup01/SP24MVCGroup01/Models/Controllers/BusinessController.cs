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
        private IAppUserRepo iAppUserRepo;

        public BusinessController(IBusinessRepo businessRepo, IAppUserRepo appUserRepo)
        {
            this.iBusinessRepo = businessRepo;
            this.iAppUserRepo = appUserRepo;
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
                string appUserID = this.iAppUserRepo.GetAppUserId();
                //ADD
                //Create new object
                Business business = new Business(viewModel.BusinessName, viewModel.AID.Value);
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
            //Find Existing Record
            Business business = this.iBusinessRepo.FindBusiness(businessID);
            BusinessViewModel viewModel = new BusinessViewModel();
            CreateDropDownLists();
            viewModel.BusinessID = business.BusinessID;
            viewModel.BusinessName = business.BusinessName;
            viewModel.Street = business.Address.Street;
            viewModel.City = business.Address.City;
            viewModel.State = business.Address.State;
            viewModel.Zip = business.Address.Zip;
            viewModel.Country = business.Address.Country;

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]

        public IActionResult EditBusiness(BusinessViewModel viewModel)
        {
            List<Business> existingBusinesses = this.iBusinessRepo.ListAllBusiness();
                
            if (ModelState.IsValid)
            {
                //Find Existing Record
                Business business = this.iBusinessRepo.FindBusiness(viewModel.BusinessID.Value);

                //Update Values
                viewModel.BusinessID = business.BusinessID;
                viewModel.BusinessName = business.BusinessName;
                viewModel.Street = business.Address.Street;
                viewModel.City = business.Address.City;
                viewModel.State = business.Address.State;
                viewModel.Zip = business.Address.Zip;
                viewModel.Country = business.Address.Country;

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
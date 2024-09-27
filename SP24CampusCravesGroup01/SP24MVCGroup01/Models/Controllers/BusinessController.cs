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
            if (ModelState.IsValid)
            {
                string appUserID = this.iAppUserRepo.GetAppUserID();
                //ADD
                //Create new object
                Business business = new Business(viewModel.BusinessID.Value, viewModel.BusinessName.Value, viewModel.Menus.Value, 
                    viewModel.BusinessSchedules.Value, viewModel.BusinessAdmins.Value, viewModel.Address.Value);
                //Save in the database
                int businessID = this.iBusinessRepo.AddBusiness(business);
                return RedirectToAction("SearchBusiness");
            }
            else
            {
                //NOT ADD
                return View(viewModel);
            }

        }
    }
}
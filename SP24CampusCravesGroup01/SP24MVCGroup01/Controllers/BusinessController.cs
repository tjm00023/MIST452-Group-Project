using GoogleMaps.LocationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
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
        private IScheduleRepo iBusinessScheduleRepo;
        private IAppUserRepo iAppUserRepo;

        public BusinessController(IBusinessRepo businessRepo, IAddressRepo addressRepo, IScheduleRepo businessScheduleRepo, IAppUserRepo appUserRepo)
        {
            this.iBusinessRepo = businessRepo;
            this.iAddressRepo = addressRepo;
            this.iBusinessScheduleRepo = businessScheduleRepo;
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
        public IActionResult SearchBusinesses(SearchBusinessViewModel viewModel) //Search Inputs
        {
            CreateDropDownLists();

            //Get all businesses
            List<Business> businesses = this.iBusinessRepo.ListAllBusiness();
            //if user searches by businessID, filter result
            if (!String.IsNullOrEmpty(viewModel.BusinessName))
            {
                businesses = businesses.Where(b => b.BusinessName.ToLower().Contains(viewModel.BusinessName.Trim().ToLower())).ToList();
            }
            //if user searches by AddressName, filter result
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
        public IActionResult ConfirmDeleteBusiness(int businessID)
        {
            Business business = this.iBusinessRepo.FindBusiness(businessID);
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            CreateDropDownLists();
            viewModel.BusinessID = business.BusinessID;
            viewModel.BusinessName = business.BusinessName;
            viewModel.MenuItems = business.MenuItems;
            viewModel.Schedules = business.Schedules;
            viewModel.BusinessAdmins = business.BusinessAdmins;
            viewModel.AddressName = business.Address.AddressName;
            return View(viewModel);

        }
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteBusiness(int businessID)
        {
            Business business = this.iBusinessRepo.FindBusiness(businessID);
            this.iBusinessRepo.DeleteBusiness(business);
            return RedirectToAction("SearchBusinesses");
        }

        //ADD BUSINESS
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddBusiness()
        {
            BusinessViewModel viewModel = new BusinessViewModel();

            //Creates drop-downs for BusinessType and CuisineType
            ViewData["BusinessType"] = new SelectList(Enum.GetValues(typeof(BusinessType)));
            ViewData["CuisineType"] = new SelectList(Enum.GetValues(typeof(CuisineType)));

            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddBusiness(BusinessViewModel viewModel)
        {
            List<Business> existingBusinesses = this.iBusinessRepo.ListAllBusiness();

            //PRECHECKS
            

            if (ModelState.IsValid)
            {
                //Handles the multi-selected BusinessType and CuisineType
                List<BusinessType> selectedBusinessTypes = viewModel.BusinessTypes.ToList();
                List<CuisineType> selectedCuisineTypes = viewModel.CuisineTypes.ToList();

                //ADD
                //Create new object
                Address address = new Address(viewModel.Street, viewModel.City, viewModel.State, viewModel.Zip, viewModel.Country);
                this.iAddressRepo.AddAddress(address);
                Business business = new Business(viewModel.BusinessName, viewModel.PhoneNumber, viewModel.BusinessTypes.FirstOrDefault(), viewModel.CuisineTypes.FirstOrDefault(), address.AID);

                //Save in the database
                int businessID = this.iBusinessRepo.AddBusiness(business);

                foreach (DayOfWeek dayOfWeek in Enum.GetValues(typeof(DayOfWeek)))
                {
                    Schedule schedule = new Schedule
                    {
                        BusinessID = businessID,
                        DayOfWeek = dayOfWeek,
                        OpenTime = new TimeSpan(0,0,0),
                        CloseTime = new TimeSpan(0,0,0),
                        IsClosed = true
                    };
                    this.iBusinessScheduleRepo.AddSchedule(schedule);
                }

               
                return RedirectToAction("SearchBusinesses");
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

            viewModel.BusinessID = business.BusinessID;
            viewModel.BusinessName = business.BusinessName;
            viewModel.Street = business.Address.Street;
            viewModel.City = business.Address.City;
            viewModel.State = business.Address.State;
            viewModel.Zip = business.Address.Zip;
            viewModel.Country = business.Address.Country;
            viewModel.PhoneNumber = business.BusinessPhoneNumber;

            viewModel.BusinessTypes = new List<BusinessType> { business.BusinessType };
            viewModel.CuisineTypes = new List<CuisineType> { business.CuisineType };

            ViewData["BusinessType"] = new SelectList(Enum.GetValues(typeof(BusinessType)));
            ViewData["CuisineType"] = new SelectList(Enum.GetValues(typeof(CuisineType)));

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]

        public IActionResult EditBusiness(BusinessViewModel viewModel)
        {
                
            if (ModelState.IsValid)
            {
                //Find Existing Record
                Business business = this.iBusinessRepo.FindBusiness(viewModel.BusinessID.Value);

                //Update Values
                business.BusinessName = viewModel.BusinessName;
                business.Address.Street = viewModel.Street;
                business.Address.City = viewModel.City;
                business.Address.State = viewModel.State;
                business.Address.Zip = viewModel.Zip;
                business.Address.Country = viewModel.Country;
                business.BusinessPhoneNumber = viewModel.PhoneNumber;

                business.BusinessType = viewModel.BusinessTypes.FirstOrDefault();
                business.CuisineType = viewModel.CuisineTypes.FirstOrDefault(); 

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

        public IActionResult ShowBusinessDetails(int businessID)
        {
            Business business = this.iBusinessRepo.FindBusiness(businessID);

            var locationService = new GoogleLocationService("REDACTED_GOOGLE_KEY");
            
            var location = locationService.GetLatLongFromAddress(business.Address.AddressName);

            double latitude = location.Latitude;
            double longitude = location.Longitude;

            if (latitude != null && longitude != null)
            {
                string label = business.BusinessName;
                ViewData["businessMapMarker"] = JsonConvert.SerializeObject(new MapMarker(business.BusinessID, label, longitude, latitude, "Blue"));
            }

            return View(business);
        }
    }
}
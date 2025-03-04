using GoogleMaps.LocationServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using SP24ClassGroup01;
using SP24ClassGroup01.ViewModel;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;


namespace SP24MVCGroup01.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventRepo iEventRepo;
        private readonly IBusinessRepo iBusinessRepo;
        private readonly IAddressRepo iAddressRepo;

        // Constructor to initialize repositories
        public EventController(IEventRepo eventRepo, IBusinessRepo businessRepo, IAddressRepo addressRepo)
        {
            this.iEventRepo = eventRepo;
            this.iBusinessRepo = businessRepo;
            this.iAddressRepo = addressRepo;
        }

        // Search Events - GET
        [HttpGet]
        public IActionResult SearchEvent()
        {
            return View(new SearchEventViewModel());
        }

        // Search Events - POST
        [HttpPost]
        public IActionResult SearchEvent(SearchEventViewModel viewModel)
        {
            // Get all events from the repository
            List<Event> events = iEventRepo.ListAllEvents();

            // Filter by Event Name (if provided)
            if (!string.IsNullOrEmpty(viewModel.EventName))
            {
                events = events
                    .Where(e => e.EventName.ToLower().Contains(viewModel.EventName.Trim().ToLower()))
                    .ToList();
            }

            // Filter by Location (if provided)
            if (!string.IsNullOrEmpty(viewModel.LocationDetails))
            {
                events = events
                    .Where(e => e.LocationDetails != null && e.LocationDetails.ToLower().Contains(viewModel.LocationDetails.Trim().ToLower()))
                    .ToList();
            }

            viewModel.SearchResult = events;
            return View(viewModel);
        }

        // Confirm Delete Event - GET (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult ConfirmDeleteEvent(int eventID)
        {
            Event eventObj = iEventRepo.FindEvent(eventID);
            if (eventObj == null) return NotFound();
            SearchEventViewModel viewModel = new SearchEventViewModel
            {
                EventID = eventObj.EventID,
                EventName = eventObj.EventName,
                StartDate = eventObj.StartDate,
                EndDate = eventObj.EndDate,
                LocationDetails = eventObj.LocationDetails
            };


            return View(viewModel);
        }


        // Delete Event - POST (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteEvent(int eventID)
        {
            Event eventObj = iEventRepo.FindEvent(eventID);
            if (eventObj == null) return NotFound();

            iEventRepo.DeleteEvent(eventObj);
            return RedirectToAction("SearchEvent");
        }

        // Add Event - GET (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddEvent()
        {
            return View(new EventViewModel());
        }

        // Add Event - POST (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddEvent(EventViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            // Create and save address
            Address address = new Address(viewModel.Street, viewModel.City, viewModel.State, viewModel.Zip, viewModel.Country);
            iAddressRepo.AddAddress(address);

            // Create new event and assign full address as location details
            Event eventObj = new Event(viewModel.EventName, viewModel.StartDate, viewModel.EndDate, viewModel.CollegeID)
            {
                LocationDetails = $"{viewModel.Street}, {viewModel.City}, {viewModel.State} {viewModel.Zip}, {viewModel.Country}"
            };

            iEventRepo.AddEvent(eventObj);
            return RedirectToAction("SearchEvent");
        }

        // Edit Event - GET (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult EditEvent(int eventID)
        {
            Event eventObj = iEventRepo.FindEvent(eventID);
            if (eventObj == null) return NotFound();

            var viewModel = new EventViewModel
            {
                EventID = eventObj.EventID,
                EventName = eventObj.EventName,
                StartDate = eventObj.StartDate,
                EndDate = eventObj.EndDate,
                CollegeID = eventObj.CollegeID,
                LocationDetails = eventObj.LocationDetails
            };

            return View(viewModel);
        }

        // Edit Event - POST (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult EditEvent(EventViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            Event eventObj = iEventRepo.FindEvent(model.EventID.Value);
            if (eventObj == null) return NotFound();

            // Update event details
            eventObj.EventName = model.EventName;
            eventObj.StartDate = model.StartDate;
            eventObj.EndDate = model.EndDate;
            eventObj.CollegeID = model.CollegeID;
            eventObj.BusinessID = model.BusinessID;
            eventObj.LocationDetails = model.LocationDetails;

            iEventRepo.EditEvent(eventObj);
            return RedirectToAction("SearchEvent");
        }

        // Alternative way to access SearchEvent
        public IActionResult SearchEvents()
        {
            return View("SearchEvent", new SearchEventViewModel());
        }
    }
}



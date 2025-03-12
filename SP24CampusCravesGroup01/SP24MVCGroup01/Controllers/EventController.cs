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
        private readonly IScheduleRepo iScheduleRepo;

        // Constructor to initialize repositories
        public EventController(IEventRepo eventRepo, IBusinessRepo businessRepo, IAddressRepo addressRepo, IScheduleRepo scheduleRepo)
        {
            this.iEventRepo = eventRepo;
            this.iBusinessRepo = businessRepo;
            this.iAddressRepo = addressRepo;
            this.iScheduleRepo = scheduleRepo;
        }

        // Search Events - GET
        [HttpGet]
        public IActionResult SearchEvent()
        {
            return View(new SearchEventViewModel());
        }

        [HttpPost]
        public IActionResult SearchEvent(SearchEventViewModel viewModel)
        {
            List<Event> events = iEventRepo.ListAllEvents();

            // Filter by EventName if it's provided
            if (!string.IsNullOrEmpty(viewModel.EventName))
            {
                events = events
                    .Where(e => e.EventName != null && e.EventName.ToLower().Contains(viewModel.EventName.Trim().ToLower()))
                    .ToList();
            }

            // Filter by AddressName if it's provided
            if (!string.IsNullOrEmpty(viewModel.AddressName))
            {
                events = events
                    .Where(e => e.Address != null && e.Address.AddressName.ToLower().Contains(viewModel.AddressName.Trim().ToLower()))
                    .ToList();
            }

            // Set the filtered events to the view model's search result
            viewModel.SearchResult = events;

            // Return the view with the updated view model
            return View(viewModel);
        }

        // Confirm Delete Event - GET (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult ConfirmDeleteEvent(int eventID)
        {
            Event eventObj = iEventRepo.FindEvent(eventID);
            if (eventObj == null) return NotFound();

            // Convert Schedule entities to ScheduleViewModel
            var scheduleViewModels = eventObj.Schedules.Select(s => new ScheduleViewModel
            {
                ScheduleID = s.ScheduleID,
                DayOfWeek = s.DayOfWeek,
                OpenTime = s.OpenTime,
                CloseTime = s.CloseTime,
                IsClosed = s.IsClosed,
                EventID = s.EventID,
                EventName = eventObj.EventName
            }).ToList();

            var viewModel = new SearchEventViewModel
            {
                EventID = eventObj.EventID,
                EventName = eventObj.EventName,
                AddressName = eventObj.Address != null ? eventObj.Address.AddressName : "No Address Available",
                Schedules = scheduleViewModels
            };

            return View("DeleteEvent", viewModel);
        }

        // Delete Event - POST (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteEvent(int eventID)
        {
            // Find the event by ID
            Event eventObj = this.iEventRepo.FindEvent(eventID);

            // If event not found, return NotFound()
            if (eventObj == null) return NotFound();

            // Delete the event
            this.iEventRepo.DeleteEvent(eventObj);

            // Redirect to the search page
            return RedirectToAction("SearchEvent");
        }

        // Add Event - GET (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddEvent()
        {
            return View(new EventViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddEvent(EventViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            // Create and save address
            int addressID = iAddressRepo.AddAddress(new Address(viewModel.Street, viewModel.City, viewModel.State, viewModel.Zip, viewModel.Country));

            // Retrieve the saved address from the database
            Address address = iAddressRepo.FindAddress(addressID);

            // Create the new event
            Event eventObj = new Event(viewModel.EventName, viewModel.EventDetails)
            {
                Address = address,  // Use the retrieved address
                CollegeID = viewModel.CollegeID
            };

            // Save the event
            iEventRepo.AddEvent(eventObj);

            // Add event schedules if provided
            foreach (ScheduleViewModel schedule in viewModel.Schedules)
            {
                Schedule newSchedule = new Schedule
                {
                    DayOfWeek = schedule.DayOfWeek,
                    OpenTime = schedule.OpenTime,
                    CloseTime = schedule.CloseTime,
                    IsClosed = schedule.IsClosed,
                    Type = Schedule.ScheduleType.Event,
                    EventID = eventObj.EventID
                };

                iScheduleRepo.AddSchedule(newSchedule);
            }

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
                EventDetails = eventObj.EventDetails,
                CollegeID = eventObj.CollegeID,

                Street = eventObj.Address?.Street,
                City = eventObj.Address?.City,
                State = eventObj.Address?.State,
                Zip = eventObj.Address?.Zip,
                Country = eventObj.Address?.Country,

                Schedules = eventObj.Schedules.Select(s => new ScheduleViewModel
                {
                    ScheduleID = s.ScheduleID,
                    DayOfWeek = s.DayOfWeek,
                    OpenTime = s.OpenTime,
                    CloseTime = s.CloseTime,
                    IsClosed = s.IsClosed,
                    EventID = s.EventID,
                    EventName = eventObj.EventName
                }).ToList()
            };

            return View(viewModel);
        }

        // Edit Event - POST (Admin Only)
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult EditEvent(EventViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            // Find the event by its ID
            Event eventObj = iEventRepo.FindEvent(viewModel.EventID.Value);
            if (eventObj == null) return NotFound();

            eventObj.EventName = viewModel.EventName;
            eventObj.EventDetails = viewModel.EventDetails ?? "Default Event Details";
            eventObj.CollegeID = viewModel.CollegeID;

            // Update Address if necessary
            if (!string.IsNullOrEmpty(viewModel.Street) ||
                !string.IsNullOrEmpty(viewModel.City) ||
                !string.IsNullOrEmpty(viewModel.State) ||
                !string.IsNullOrEmpty(viewModel.Zip) ||
                !string.IsNullOrEmpty(viewModel.Country))
            {
                if (eventObj.Address == null)
                {
                    // If no address exists, create a new one
                    eventObj.Address = new Address();
                }

                // Update the address fields
                eventObj.Address.Street = viewModel.Street;
                eventObj.Address.City = viewModel.City;
                eventObj.Address.State = viewModel.State;
                eventObj.Address.Zip = viewModel.Zip;
                eventObj.Address.Country = viewModel.Country;
            }
            else
            {
                ModelState.AddModelError("Address", "Address is incomplete or invalid.");
                return View(viewModel);
            }

            // Update schedules for the event
            if (viewModel.Schedules != null)
            {
                foreach (var schedule in viewModel.Schedules)
                {
                    var existingSchedule = iScheduleRepo.FindSchedule(schedule.ScheduleID.Value);
                    if (existingSchedule != null)
                    {
                        // Update existing schedule
                        existingSchedule.DayOfWeek = schedule.DayOfWeek;
                        existingSchedule.OpenTime = schedule.OpenTime;
                        existingSchedule.CloseTime = schedule.CloseTime;
                        existingSchedule.IsClosed = schedule.IsClosed;

                        iScheduleRepo.EditSchedule(existingSchedule);
                    }
                    else
                    {
                        // Add new schedule if it doesn't exist
                        var newSchedule = new Schedule
                        {
                            DayOfWeek = schedule.DayOfWeek,
                            OpenTime = schedule.OpenTime,
                            CloseTime = schedule.CloseTime,
                            IsClosed = schedule.IsClosed,
                            Type = Schedule.ScheduleType.Event,
                            EventID = eventObj.EventID
                        };

                        iScheduleRepo.AddSchedule(newSchedule);
                    }
                }
            }

            // Save the updated event to the repository
            iEventRepo.EditEvent(eventObj);

            return RedirectToAction("SearchEvent");
        }

        // Search Events - GET (Admin Only)
        public IActionResult SearchEvents()
        {
            return View("SearchEvent", new SearchEventViewModel());
        }
    }
}

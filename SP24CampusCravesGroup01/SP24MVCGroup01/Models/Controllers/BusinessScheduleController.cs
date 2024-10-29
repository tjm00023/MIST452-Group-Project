using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Models.Controllers
{
    public class BusinessScheduleController : Controller
    {
        private IBusinessScheduleRepo iBusinessScheduleRepo;

        public BusinessScheduleController(IBusinessScheduleRepo businessScheduleRepo)
        {
            this.iBusinessScheduleRepo = businessScheduleRepo;
        }
        [HttpGet]
        public IActionResult AddBusinessSchedule(int businessId)
        {
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel
            {
                BusinessID = businessId
            };
            return View(viewModel);
        }
        [HttpPost]
        public IActionResult AddBusinessSchedule(BusinessScheduleViewModel viewModel)
        {
            try
            {
                // Precheck: Ensure the model state is valid
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                // Precheck: Check if a schedule already exists for this day and business
                if (iBusinessScheduleRepo.ScheduleExists(viewModel.BusinessID, viewModel.DayOfWeek))
                {
                    ModelState.AddModelError("", "A schedule for this day already exists. Please edit the existing schedule instead.");
                    return View(viewModel); // Returns view with error message
                }

                // Precheck: Ensure that CloseTime is after OpenTime if not closed
                if (!viewModel.IsClosed && viewModel.CloseTime <= viewModel.OpenTime)
                {
                    ModelState.AddModelError("CloseTime", "Closing time must be after opening time.");
                    return View(viewModel);
                }

                // Map ViewModel to BusinessSchedule entity
                var businessSchedule = new BusinessSchedule
                {
                    DayOfWeek = viewModel.DayOfWeek,
                    OpenTime = viewModel.IsClosed ? null : viewModel.OpenTime, // Set to null if closed
                    CloseTime = viewModel.IsClosed ? null : viewModel.CloseTime, // Set to null if closed
                    IsClosed = viewModel.IsClosed,
                    BusinessID = viewModel.BusinessID
                };

                // Add to the repository
                iBusinessScheduleRepo.AddBusinessSchedule(businessSchedule);
                

                // Redirect to a confirmation page or another action after success
                return RedirectToAction("Success"); // Replace "Success" with the actual success action/view name
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while saving the schedule. Please try again.");
                return View(viewModel);
            }
        }
    }
}

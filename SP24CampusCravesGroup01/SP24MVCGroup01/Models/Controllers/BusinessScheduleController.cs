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
                // If the schedule is marked as closed, remove validation errors for OpenTime and CloseTime
                if (viewModel.IsClosed)
                {
                    ModelState.Remove("OpenTime");
                    ModelState.Remove("CloseTime");
                }

                // Precheck: Check if a schedule already exists for this day and business
                if (iBusinessScheduleRepo.ScheduleExists(viewModel.BusinessID, viewModel.DayOfWeek))
                {
                    ModelState.AddModelError("", "A schedule for this day already exists. Please edit the existing schedule instead.");
                    return View(viewModel);
                }

                // Precheck: Ensure that CloseTime is after OpenTime if not closed
                if (!viewModel.IsClosed && viewModel.CloseTime <= viewModel.OpenTime)
                {
                    ModelState.AddModelError("CloseTime", "Closing time must be after opening time.");
                    return View(viewModel);
                }

                // Precheck: Ensure the model state is valid
                if (!ModelState.IsValid)
                {
                    // Map ViewModel to BusinessSchedule entity
                    var businessSchedule = new BusinessSchedule(viewModel.DayOfWeek, viewModel.OpenTime.Value, viewModel.CloseTime.Value, viewModel.BusinessID);                 
                    
                    iBusinessScheduleRepo.AddBusinessSchedule(businessSchedule);

                    return RedirectToAction("Index");//Change to BusinessDetailsPage when it gets completed
                }
                else
                {
                    return View(viewModel);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while saving the schedule. Please try again.");
                return View(viewModel);
            }
        }
    }
}

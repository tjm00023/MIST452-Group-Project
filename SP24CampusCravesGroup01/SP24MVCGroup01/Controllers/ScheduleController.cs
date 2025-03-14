using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Models.Controllers
{
    public class ScheduleController : Controller
    {
        private IScheduleRepo iScheduleRepo;

        public ScheduleController(IScheduleRepo ScheduleRepo)
        {
            this.iScheduleRepo = ScheduleRepo;
        }
        [HttpGet]
        public IActionResult EditSchedule(int scheduleID)
        {
            Schedule schedule = this.iScheduleRepo.FindSchedule(scheduleID);

            ScheduleViewModel viewModel = new ScheduleViewModel();
            viewModel.BusinessID = schedule.BusinessID;
            viewModel.EventID = schedule.EventID;
            viewModel.ScheduleID = schedule.ScheduleID;
            viewModel.OpenTime = schedule.OpenTime;
            viewModel.CloseTime = schedule.CloseTime;
            viewModel.IsClosed = schedule.IsClosed;

            return View(viewModel);
        }
        [HttpPost]
        public IActionResult EditSchedule(ScheduleViewModel viewModel) 
        {
            if(ModelState.IsValid) 
            {
                // Check if opentime is before closetime
                if (viewModel.OpenTime.HasValue && viewModel.CloseTime.HasValue && viewModel.OpenTime >= viewModel.CloseTime)
                {
                    ModelState.AddModelError("OpenTime", "Open Time must be earlier than Close Time.");
                }

                // Ensure the schedule belongs to either a Business or an Event, not both
                if (viewModel.BusinessID.HasValue && viewModel.EventID.HasValue)
                {
                    ModelState.AddModelError("", "A schedule cannot belong to both a Business and an Event.");
                }
                else if (!viewModel.BusinessID.HasValue && !viewModel.EventID.HasValue)
                {
                    ModelState.AddModelError("", "A schedule must belong to either a Business or an Event.");
                }

                Schedule schedule = this.iScheduleRepo.FindSchedule(viewModel.ScheduleID.Value);

                schedule.OpenTime = viewModel.OpenTime;
                schedule.CloseTime = viewModel.CloseTime;
                schedule.IsClosed = viewModel.IsClosed;

                this.iScheduleRepo.EditSchedule(schedule);
                // Redirect to either business or event
                // If has business id ...
                if (viewModel.BusinessID.HasValue)
                {
                    return RedirectToAction("ShowBusinessDetails", "Business", new { businessID = viewModel.BusinessID });
                }
                // if has event id
                else if (viewModel.EventID.HasValue)
                {
                    return RedirectToAction("ShowEventDetails", "Event", new { eventID = viewModel.EventID });
                }

                return View(viewModel);
            }
            else
            {
                return View(viewModel);
            }
        }
    }
}

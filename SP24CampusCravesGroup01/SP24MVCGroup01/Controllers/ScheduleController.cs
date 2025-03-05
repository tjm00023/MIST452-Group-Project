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
        public IActionResult EditBusinessSchedule(ScheduleViewModel viewModel) 
        {
            if(ModelState.IsValid) 
            {
                Schedule schedule = this.iScheduleRepo.FindSchedule(viewModel.ScheduleID.Value);

                schedule.OpenTime = viewModel.OpenTime;
                schedule.CloseTime = viewModel.CloseTime;
                schedule.IsClosed = viewModel.IsClosed;

                this.iScheduleRepo.EditSchedule(schedule);
                //Change Redirect to BusinessDetails when BusinessDetails done
                return RedirectToAction("ShowBusinessDetails", "Business", new {businessID = viewModel.BusinessID});
            }
            else
            {
                return View(viewModel);
            }
        }
    }
}

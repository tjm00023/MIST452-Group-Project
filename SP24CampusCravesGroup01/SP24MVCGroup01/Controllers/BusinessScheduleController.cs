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
        public IActionResult EditBusinessSchedule(int businessScheduleID)
        {
            BusinessSchedule businessSchedule = this.iBusinessScheduleRepo.FindBusinessSchedule(businessScheduleID);

            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();
            viewModel.BusinessID = businessSchedule.BusinessID;
            viewModel.BSID = businessSchedule.BSID;
            viewModel.OpenTime = businessSchedule.OpenTime;
            viewModel.CloseTime = businessSchedule.CloseTime;
            viewModel.IsClosed = businessSchedule.IsClosed;

            return View(viewModel);
        }
        [HttpPost]
        public IActionResult EditBusinessSchedule(BusinessScheduleViewModel viewModel) 
        {
            if(ModelState.IsValid) 
            {
                BusinessSchedule businessSchedule = this.iBusinessScheduleRepo.FindBusinessSchedule(viewModel.BSID.Value);

                businessSchedule.OpenTime = viewModel.OpenTime;
                businessSchedule.CloseTime = viewModel.CloseTime;
                businessSchedule.IsClosed = viewModel.IsClosed;

                this.iBusinessScheduleRepo.EditBusinessSchedule(businessSchedule);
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

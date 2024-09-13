using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class MaintenanceController : Controller
    {
        private IMaintenanceRepo iMaintenanceRepo;
        public MaintenanceController(IMaintenanceRepo maintenanceRepo)
        {
            this.iMaintenanceRepo = maintenanceRepo;
        }
        public IActionResult ListAllMaintenance(MaintenanceViewModel viewModel)
        {
            List<Maintenance> maintenances = this.iMaintenanceRepo.ListAllMaintenance();
            if (viewModel.UpcomingMaintenance)
            {
                maintenances = maintenances.Where(m => m.StartDate  >= DateTime.Today).ToList();
            }
            return View(maintenances);
        }


        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddMaintenance()
        {
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            viewModel.StartDate = DateTime.Today;
            viewModel.EndDate = DateTime.Today;
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public IActionResult AddMaintenance(MaintenanceViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                //ADD
                //Create new object
                Maintenance maintenance = new Maintenance(viewModel.StartDate.Value, viewModel.EndDate.Value, viewModel.Id, viewModel.UpcomingMaintenance);
                //Save in the database
                int MID = this.iMaintenanceRepo.AddMaintenance(maintenance);
                return RedirectToAction("Home");
            }
            else
            {
               
                //NOT ADD
                return View(viewModel);
            }

        }





    }
}

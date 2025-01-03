using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System.Numerics;

namespace SP24MVCGroup01.Controllers
{
    public class MaintenanceController : Controller
    {
        private IMaintenanceRepo iMaintenanceRepo;
        private IAppUserRepo iAppUserRepo;
        public MaintenanceController(IMaintenanceRepo maintenanceRepo, IAppUserRepo appUserRepo)
        {
            this.iMaintenanceRepo = maintenanceRepo;
            this.iAppUserRepo = appUserRepo;
        }
        [HttpGet]
        public IActionResult ListAllMaintenance()
        {
            List<Maintenance> maintenances = this.iMaintenanceRepo.ListAllMaintenance();
            MaintenanceViewModel model = new MaintenanceViewModel
            {
                Maintenances = maintenances,
                UpcomingMaintenance = false 
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult ListAllMaintenance(MaintenanceViewModel viewModel)
        {
            List<Maintenance> maintenances = this.iMaintenanceRepo.ListAllMaintenance();
            if (viewModel.UpcomingMaintenance)
            {
                maintenances = maintenances.Where(m => m.StartDate >= DateTime.Today).ToList();
            }
            viewModel.Maintenances = maintenances;
            //MaintenanceViewModel model = new MaintenanceViewModel
            //{
            //    UpcomingMaintenance = viewModel.UpcomingMaintenance,
            //    Maintenances = maintenances
            //};

            return View(viewModel);
        }

        [HttpGet]
        [Authorize(Roles = "Administrator,AppAdmin")]

        public IActionResult AddMaintenance()
        {
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            viewModel.StartDate = DateTime.Today;
            viewModel.EndDate = DateTime.Today;
            return View(viewModel);
        }

        //BUTTON
        [HttpPost]
        [Authorize(Roles = "Administrator,AppAdmin")]

        public IActionResult AddMaintenance(MaintenanceViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                string appUserId = this.iAppUserRepo.GetAppUserId();
                //ADD
                //Create new object
                Maintenance maintenance = new Maintenance(viewModel.StartDate.Value, viewModel.EndDate.Value, appUserId);
                //Save in the database
                int MID = this.iMaintenanceRepo.AddMaintenance(maintenance);
                return RedirectToAction("ListAllMaintenance");
            }
            else
            {
               
                //NOT ADD
                return View(viewModel);
            }

        }

        public void CreateDropDownLists()
        {
            List<Maintenance> maintenance = this.iMaintenanceRepo.ListAllMaintenance();

            //BAG - Data structure
            ViewData["AllMaintenance"] = new SelectList(maintenance, "StartDate", "EndDate");
        }

        [HttpGet]
        [Authorize(Roles = "Administrator,AppAdmin")]
        public IActionResult EditMaintenance(int maintenanceID)
        {
            Maintenance maintenance = this.iMaintenanceRepo.FindMaintenance(maintenanceID);

            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            CreateDropDownLists();
            viewModel.StartDate = maintenance.StartDate;
            viewModel.EndDate = maintenance.EndDate;
            viewModel.MID = maintenance.MID;

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,AppAdmin")]
        public IActionResult EditMaintenance(MaintenanceViewModel viewModel)
        {
            string appUserId = this.iAppUserRepo.GetAppUserId();
            List<Maintenance> existingMaintenances = this.iMaintenanceRepo.ListAllMaintenance();
            //Duplicate check based on startdate and Id
            if (existingMaintenances.Where(m => m.Id.Equals(appUserId) && m.StartDate ==
            viewModel.StartDate.Value).Any())
            {
                ModelState.AddModelError("Duplicate", "This record appears to be a duplicate! There is already a maintenacne schedualed for this time");
            }

            if (ModelState.IsValid)
            {
                //Gets Existing Record
                Maintenance maintenance = this.iMaintenanceRepo.FindMaintenance(viewModel.MID.Value);

                //Update Values
                maintenance.StartDate = viewModel.StartDate.Value;
                maintenance.EndDate = viewModel.EndDate.Value;
                

                //Save Changes 
                this.iMaintenanceRepo.EditMaintenance(maintenance);

                return RedirectToAction("ListAllMaintenance");
            }
            else
            {
                CreateDropDownLists();
                return View(viewModel);
            }
        }

    }
}

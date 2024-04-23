using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;

namespace SP24MVCGroup01.Controllers
{
    public class MaintenanceController : Controller
    {
        private IMaintenanceRepo iMaintenanceRepo;
        public MaintenanceController(IMaintenanceRepo maintenanceRepo)
        {
            this.iMaintenanceRepo = maintenanceRepo;
        }
        public IActionResult ListAllMaintenance()
        {
            List<Maintenance> maintenances = this.iMaintenanceRepo.ListAllMaintenance();
            return View(maintenances);
        }
    }
}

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
        
    }
}

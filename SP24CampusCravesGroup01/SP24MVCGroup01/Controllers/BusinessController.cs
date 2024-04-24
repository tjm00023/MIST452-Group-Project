using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System.Diagnostics.CodeAnalysis;

namespace SP24MVCGroup01.Controllers
{
    public class BusinessController : Controller
    {
        private IBusinessRepo iBusinessRepo;
        public BusinessController(IBusinessRepo businessRepo)
        {
            this.iBusinessRepo = businessRepo;
        }
        [HttpGet]
        public IActionResult SearchBusinesses()
        {
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            //CreateDropDownLists();


            return View(viewModel);
        }
    }
}

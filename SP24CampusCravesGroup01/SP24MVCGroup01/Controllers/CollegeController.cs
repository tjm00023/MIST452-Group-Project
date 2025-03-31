using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;

namespace SP24MVCGroup01.Controllers
{
    public class CollegeController : Controller
    {
        private ICollegeRepo iCollegeRepo;
        private IAddressRepo iAddressRepo;

        public CollegeController(ICollegeRepo collegeRepo, IAddressRepo iAddressRepo)
        {
            this.iCollegeRepo = collegeRepo;
            this.iAddressRepo = iAddressRepo;
        }

        [HttpGet]
        public IActionResult SearchColleges()
        {
            SearchCollegeViewModel viewModel = new SearchCollegeViewModel();
            CreateDropDownLists();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SearchColleges(SearchCollegeViewModel viewModel) //Search Inputs
        {
            CreateDropDownLists();

            //Get all colleges
            List<College> colleges = this.iCollegeRepo.ListAllColleges();
            //if user searches by collegeID, filter result
            if (!String.IsNullOrEmpty(viewModel.CollegeName))
            {
                colleges = colleges.Where(c => c.CollegeName.ToLower().Contains(viewModel.CollegeName.Trim().ToLower())).ToList();
            }
            //if user searches by AddressName, filter result
            if (!String.IsNullOrEmpty(viewModel.AddressName))
            {
                colleges = colleges.Where(c => c.Address.AddressName.ToLower().Contains(viewModel.AddressName.Trim().ToLower())).ToList();
            }
            //return result to user
            viewModel.SearchResult = colleges;
            return View(viewModel);
        }

        public void CreateDropDownLists()
        {
            List<College> colleges = this.iCollegeRepo.ListAllColleges();

            ViewData["AllColleges"] = new SelectList(colleges, "CollegeID", "CollegeName");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}

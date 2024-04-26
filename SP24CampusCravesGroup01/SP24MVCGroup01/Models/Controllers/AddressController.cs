using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;

namespace SP24MVCGroup01.Models.Controllers
{
    public class AddressController : Controller
    {
        private IAddressRepo iAddressRepo;
        public AddressController(IAddressRepo addressRepo)
        {
            this.iAddressRepo = addressRepo;
        }

        public IActionResult ListAllAddress()
        {
            List<Address> addresses = this.iAddressRepo.ListAllAddress();
            return View(addresses);
        }
    }
}

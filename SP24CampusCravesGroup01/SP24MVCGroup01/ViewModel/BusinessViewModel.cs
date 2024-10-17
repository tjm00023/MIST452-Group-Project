using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class BusinessViewModel
    {
        public int? BusinessID { get; set; }

        [Required]
        public string BusinessName { get; set; }

        [Required]
        public List<Menu> Menus { get; set; }

        [Required]
        public List<BusinessSchedule> BusinessSchedules { get; set; }

        [Required]
        public List<BusinessAdmin> BusinessAdmins { get; set; }

        [Required]
        public string Address { get; set; }
    }
}


using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class MaintenanceViewModel
    {
      
        public int? MID { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        [Required]
        public bool UpcomingMaintenance { get; set; }
        public IEnumerable<Maintenance> Maintenances { get; set; }



    }
}

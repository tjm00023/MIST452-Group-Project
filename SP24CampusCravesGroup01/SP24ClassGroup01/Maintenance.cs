using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Maintenance
    {
        [Key]
        public int MID { get; set; }

        [Required]
        public DateTime? StartDate { get; set; }

        [Required]
        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime CreationDateTime { get; set; } = DateTime.Now;

        [Required]
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Scheduled;

       
        //Foreign Key
        [Required]
        public string Id { get; set; }
        [ForeignKey(nameof(Id))]
        public AppAdmin AppAdmin { get; set; }

        public Maintenance(DateTime startDate, DateTime endDate, string id)
        {
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.Id = id;
        }
        //Default
        public Maintenance()
        {
            
        }

        public enum MaintenanceStatus
        {
            Scheduled,
            InProgress,
            Delayed,
            Complete,
            Rescheduled
        }
    }
}

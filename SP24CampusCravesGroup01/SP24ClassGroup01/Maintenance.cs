using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Maintenance
    {
        [Key]
        [Required]
        public int MID { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        //Foreign Key
        [Required]
        public int Id { get; set; }
        [ForeignKey(nameof(Id))]
        public AppUser AppUser { get; set; }

        public Maintenance(int mID,  DateTime startDate, DateTime endDate)
        {
            this.MID = mID;
            this.StartDate = startDate;
            this.EndDate = endDate;
        }
    }
}

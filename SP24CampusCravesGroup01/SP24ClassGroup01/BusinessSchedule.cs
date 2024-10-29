using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class BusinessSchedule
    {
        [Key]
        public int BSID { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeOnly? OpenTime { get; set; }
        [Required]
        public TimeOnly? CloseTime { get; set; }
        [Required]
        public bool IsClosed { get; set; } = false;

        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business {  get; set; }


        public BusinessSchedule(DayOfWeek day, TimeOnly openTime, TimeOnly closeTime, int businessID)
        {
            this.DayOfWeek = day;
            this.OpenTime = openTime;
            this.CloseTime = closeTime;
            this.BusinessID = businessID;
        }

        public BusinessSchedule()
        {
            
        }
    }
}

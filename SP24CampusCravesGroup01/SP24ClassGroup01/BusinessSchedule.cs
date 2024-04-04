using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }

        public BusinessSchedule( int bSID, DateTime startDate, DateTime endDate)
        {
            this.BSID = bSID;  
            this.StartDate = startDate;
            this.EndDate = endDate;
        }

        public BusinessSchedule()
        {
            
        }
    }
}

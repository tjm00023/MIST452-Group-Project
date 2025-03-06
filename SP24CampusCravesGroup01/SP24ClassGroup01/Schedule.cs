using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Schedule
    {
        [Key]
        public int ScheduleID { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeSpan? OpenTime { get; set; }
        [Required]
        public TimeSpan? CloseTime { get; set; }
        [Required]
        public bool IsClosed { get; set; } = false;
        [Required]
        // This lets us differ between schedules for businesses and events
        public ScheduleType Type { get; set; }

        public int? BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business {  get; set; }

        public int? EventID { get; set; }
        [ForeignKey(nameof(EventID))]
        public Event Event { get; set; }

        public Schedule(DayOfWeek day, TimeSpan openTime, TimeSpan closeTime, ScheduleType type)
        {
            this.DayOfWeek = day;
            this.OpenTime = openTime;
            this.CloseTime = closeTime;
            this.Type = type;
        }

        public Schedule()
        {
            
        }

        public enum ScheduleType
        {
            Business,
            Event
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class ScheduleViewModel
    {
        public int? ScheduleID { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeSpan? OpenTime { get; set; }
        [Required]
        public TimeSpan? CloseTime { get; set; }
        [Required]
        public bool IsClosed { get; set; }
        public int? BusinessID { get; set; }
        public string? BusinessName { get; set; }
        public int? EventID { get; set; }
        public string? EventName
        {
            get; set;
        }
    }
}

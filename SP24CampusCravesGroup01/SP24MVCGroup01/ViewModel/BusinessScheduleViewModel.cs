using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class BusinessScheduleViewModel
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public TimeSpan? OpenTime { get; set; }
        [Required]
        public TimeSpan? CloseTime { get; set; }
        [Required]
        public bool IsClosed { get; set; }
        [Required]
        public int BusinessID { get; set; }

    }
}

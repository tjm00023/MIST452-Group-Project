using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class BusinessScheduleViewModel
    {
        public int? BSID { get; set; }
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
        public string? BusinessName { get; set; }

    }
}

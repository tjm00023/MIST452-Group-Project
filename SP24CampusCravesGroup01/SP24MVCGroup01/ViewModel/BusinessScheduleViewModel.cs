using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class BusinessScheduleViewModel
    {
        // Indicates the day this schedule represents.
        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        // Each day can have one or more shifts.
        public List<ShiftViewModel> Shifts { get; set; } = new List<ShiftViewModel>();

        // Business-level info.
        [Required]
        public int BusinessID { get; set; }
        public string? BusinessName { get; set; }

        // A convenience property if you want to know whether the entire day is closed.
        public bool IsClosed => Shifts.Any() && Shifts.All(s => s.IsClosed);
    }

    public class ShiftViewModel
    {
        // Optional identifier for editing existing shifts.
        public int? BSID { get; set; }

        [Required]
        public TimeSpan? OpenTime { get; set; }

        [Required]
        public TimeSpan? CloseTime { get; set; }

        // Indicates if this particular shift is closed.
        [Required]
        public bool IsClosed { get; set; }
        // New property to mark a shift for deletion.
        public bool IsDeleted { get; set; }
    }
}

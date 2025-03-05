using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IScheduleRepo
    {
        public int AddSchedule(Schedule schedule);
        //bool ScheduleExists(int businessId, DayOfWeek day);
        public Schedule FindSchedule(int scheduleID);

        public void EditSchedule(Schedule schedule);

    }
}

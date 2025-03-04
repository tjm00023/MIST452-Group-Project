using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IBusinessScheduleRepo
    {
        public int AddBusinessSchedule(Schedule schedule);
        //bool ScheduleExists(int businessId, DayOfWeek day);
        public Schedule FindBusinessSchedule(int businessScheduleID);

        public void EditBusinessSchedule(Schedule businessSchedule);

    }
}

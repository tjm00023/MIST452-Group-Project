using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IBusinessScheduleRepo
    {
        public int AddBusinessSchedule(BusinessSchedule schedule);
        //bool ScheduleExists(int businessId, DayOfWeek day);
        public BusinessSchedule FindBusinessSchedule(int businessScheduleID);

        public void EditBusinessSchedule(BusinessSchedule businessSchedule);

        // New method to get all schedules for a given business and day.
        List<BusinessSchedule> GetSchedulesForDay(int businessId, DayOfWeek day);
        // New method for removing specific shifts from a day's schedule
        public void DeleteBusinessSchedule(int businessScheduleID);
    }
}

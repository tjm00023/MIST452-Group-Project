using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IBusinessScheduleRepo
    {
        //public int AddBusinessSchedule(BusinessSchedule schedule);
        //bool ScheduleExists(int businessId, DayOfWeek day);
        public BusinessSchedule FindBusinessSchedule(int businessScheduleID);

        public void EditBusinessSchedule(BusinessSchedule businessSchedule);

    }
}

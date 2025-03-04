using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class BusinessScheduleRepo : IBusinessScheduleRepo
    {
        private ApplicationDbContext database;

        public BusinessScheduleRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public int AddBusinessSchedule(Schedule schedule)
        {
            this.database.Schedule.Add(schedule);
            this.database.SaveChanges();
            return schedule.ScheduleID;
        }

        //public bool ScheduleExists(int businessId, DayOfWeek day)
        //{
        //    return this.database.BusinessSchedule
        //               .Any(schedule => schedule.BusinessID == businessId && schedule.DayOfWeek == day);
        //}

        public Schedule FindBusinessSchedule(int scheduleID)
        {
            return this.database.Schedule.Where(b => b.ScheduleID == scheduleID).FirstOrDefault();
        }
        public void EditBusinessSchedule(Schedule schedule)
        {
            this.database.Schedule.Update(schedule);
            this.database.SaveChanges();
        }

    }
}

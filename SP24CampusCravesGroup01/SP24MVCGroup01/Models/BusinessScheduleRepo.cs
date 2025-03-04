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
            this.database.BusinessSchedule.Add(schedule);
            this.database.SaveChanges();
            return schedule.BSID;
        }

        //public bool ScheduleExists(int businessId, DayOfWeek day)
        //{
        //    return this.database.BusinessSchedule
        //               .Any(schedule => schedule.BusinessID == businessId && schedule.DayOfWeek == day);
        //}

        public Schedule FindBusinessSchedule(int businessScheduleID)
        {
            return this.database.BusinessSchedule.Where(b => b.BSID == businessScheduleID).FirstOrDefault();
        }
        public void EditBusinessSchedule(Schedule businessSchedule)
        {
            this.database.BusinessSchedule.Update(businessSchedule);
            this.database.SaveChanges();
        }

    }
}

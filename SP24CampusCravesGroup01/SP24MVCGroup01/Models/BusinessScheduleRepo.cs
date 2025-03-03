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

        public int AddBusinessSchedule(BusinessSchedule schedule)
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

        public BusinessSchedule FindBusinessSchedule(int businessScheduleID)
        {
            return this.database.BusinessSchedule.Where(b => b.BSID == businessScheduleID).FirstOrDefault();
        }
        public void EditBusinessSchedule(BusinessSchedule businessSchedule)
        {
            this.database.BusinessSchedule.Update(businessSchedule);
            this.database.SaveChanges();
        }

        public List<BusinessSchedule> GetSchedulesForDay(int businessId, DayOfWeek day)
        {
            return this.database.BusinessSchedule.Where(bs => bs.BusinessID == businessId && bs.DayOfWeek == day).ToList();
        }

        public void DeleteBusinessSchedule(int bsid)
        {
            BusinessSchedule schedule = this.database.BusinessSchedule.FirstOrDefault(s => s.BSID == bsid);
            if (schedule != null)
            {
                this.database.BusinessSchedule.Remove(schedule);
                this.database.SaveChanges();
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class MaintenanceRepo : IMaintenanceRepo
    {
        private ApplicationDbContext database;

        public MaintenanceRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public int AddMaintenance(Maintenance maintenance)
        {
            this.database.Maintenance.Add(maintenance);
            this.database.SaveChanges();
            return maintenance.MID;
        }

        public List<Maintenance> ListAllMaintenance()
        {
            return this.database.Maintenance.Include(m => m.AppAdmin).ThenInclude(a => a.FullName).ToList();
        }

        public void EditMaintenance(Maintenance maintenance)
        {
            this.database.Maintenance.Update(maintenance);
            this.database.SaveChanges();
        }

        public Maintenance FindMaintenance(int maintenanceID)
        {
            return this.database.Maintenance.Where(m => m.MID == maintenanceID).FirstOrDefault();
        }


    }
}

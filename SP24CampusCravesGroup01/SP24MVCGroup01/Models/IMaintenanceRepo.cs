using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IMaintenanceRepo
    {
        public List<Maintenance> ListAllMaintenance();

        public int AddMaintenance (Maintenance maintenance);

        public Maintenance FindMaintenance(int maintenanceID);

        public void EditMaintenance(Maintenance maintenance);
        // Test
    }
}

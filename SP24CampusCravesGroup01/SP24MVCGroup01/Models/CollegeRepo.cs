using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class CollegeRepo : ICollegeRepo
    {
            private ApplicationDbContext database;

            public CollegeRepo(ApplicationDbContext dBContext)
            {
                this.database = dBContext;
            }

            public void DeleteCollege(College college)
            {
                this.database.College.Remove(college);
                this.database.SaveChanges();
            }

            public College FindCollege(int collegeID)
            {
                return this.database.College.Include(c => c.Address).Include(c => c.CollegeAdmins).Where(c => c.CollegeID == collegeID).FirstOrDefault();
            }

            public List<College> ListAllColleges()
            {
                return this.database.College.Include(c => c.Address).ToList();
            }

            public int AddCollege(College college)
            {
                this.database.College.Add(college);
                this.database.SaveChanges();
                return college.CollegeID;
            }

            public void EditCollege(College college)
            {
                this.database.College.Update(college);
                this.database.SaveChanges();
            }
    }
}

using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class BusinessRepo : IBusinessRepo
    {
        private ApplicationDbContext database;

        public BusinessRepo(ApplicationDbContext dBContext)
        {
            this.database = dBContext;
        }

        public List<Business> ListAllBusiness()
        {
            return this.database.Business.Include(b => b.BusinessID).ToList();
        }
    }
}

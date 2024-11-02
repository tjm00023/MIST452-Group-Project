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

        public void DeleteBusiness(Business business)
        {
            this.database.Business.Remove(business);
            this.database.SaveChanges();
        }

        public Business FindBusiness(int businessID)
        {
            return this.database.Business.Where(b =>
           b.BusinessID == businessID).FirstOrDefault();
        }

        public List<Business> ListAllBusiness()
        {
            return this.database.Business.Include(b => b.Address).ToList();
        }

        public Business FindBusiness(int businessID)
        {
            return this.database.Business.Where(b =>
           b.BusinessID == businessID).FirstOrDefault();
        }

        public int AddBusiness(Business business)
        {
            this.database.Business.Add(business);
            this.database.SaveChanges();
            return business.BusinessID;
        }

        public void EditBusiness(Business business)
        {
            this.database.Business.Update(business);
            this.database.SaveChanges();
        }

        public void DeleteBusiness(Business business)
        {
            this.database.Business.Remove(business);
            this.database.SaveChanges();
        }
    }
}

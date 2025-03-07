using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;
using System.Security.Claims;

namespace SP24MVCGroup01.Models
{
    public class PromoRedemptionRepo : IPromoRedemptionRepo
    {
        private ApplicationDbContext database;

        public PromoRedemptionRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        // This is the same as Add, but called Claim to make more sense when coding
        public int ClaimPromotion(PromoRedemption redemption)
        {
            this.database.PromoRedemption.Add(redemption);
            this.database.SaveChanges();
            return redemption.PromoRedemptionID;
        }
        public List<PromoRedemption> ListAllPromoRedemptions()
        {
            return this.database.PromoRedemption.Include(p => p.Promotion).Include(p => p.CollegeStudent).ToList();
        }
        public PromoRedemption FindRedemption(int redemptionID)
        {
            return this.database.PromoRedemption.Include(p => p.Promotion).Include(p => p.CollegeStudent).Where(p => p.PromoRedemptionID == redemptionID).FirstOrDefault();
        }
        public void DeleteRedemption(PromoRedemption redemption)
        {
            this.database.PromoRedemption.Remove(redemption);
            this.database.SaveChanges();
        }
    }
}

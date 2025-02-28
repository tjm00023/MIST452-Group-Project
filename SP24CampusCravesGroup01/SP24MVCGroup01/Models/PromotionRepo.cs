using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class PromotionRepo : IPromotionRepo
    {
        private ApplicationDbContext database;

        public PromotionRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }
        public int AddPromotion(Promotion promotion)
        {
            this.database.Promotion.Add(promotion);
            this.database.SaveChanges();
            return promotion.PromoID;
        }
        public List<Promotion> ListAllPromotions()
        {
            return this.database.Promotion.Include(p => p.Business).ToList();
        }
        public Promotion FindPromotion(int promoID)
        {
            return this.database.Promotion.Include(p => p.Business).Where(p => p.PromoID == promoID).FirstOrDefault();
        }
        public void EditPromotion(Promotion promotion)
        {
            this.database.Promotion.Update(promotion);
            this.database.SaveChanges();
        }
        public void DeletePromotion(Promotion promotion)
        {
            this.database.Promotion.Remove(promotion);
            this.database.SaveChanges();
        }
    }
}

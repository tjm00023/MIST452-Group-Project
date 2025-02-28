using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IPromotionRepo
    {
        public int AddPromotion(Promotion promotion);

        public List<Promotion> ListAllPromotions();

        public Promotion FindPromotion(int promoID);

        public void EditPromotion(Promotion promotion);

        public void DeletePromotion(Promotion promotion);
    }
}

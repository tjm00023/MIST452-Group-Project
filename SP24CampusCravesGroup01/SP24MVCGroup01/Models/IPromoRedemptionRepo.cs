using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IPromoRedemptionRepo
    {
        public int ClaimPromotion(PromoRedemption redemption);

        public List<PromoRedemption> ListAllPromoRedemptions();

        public PromoRedemption FindRedemption(int redemptionID);

        public void DeleteRedemption(PromoRedemption redemption);
    }
}

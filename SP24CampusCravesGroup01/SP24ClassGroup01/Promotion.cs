using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Promotion
    {
        [Key]
        public int PromoID { get; set; }
        [Required]
        public string PromoTitle { get; set; }
        [Required]
        public string PromoDetails { get; set; }
        [Required]
        // This is for the amount of the discount the promotion offers
        public int PromoAmount { get; set; }
        [Required]
        // This is the number of times a promotion can be claimed
        public int PromoUses { get; set; }
        [Required]
        // This will let Businesses set when a promo will go active
        public DateTime AvailableDateTime { get; set; }
        [Required]
        // This is when the promo will expire
        public DateTime ExpirationDateTime { get; set; }

        //Business Foreign Key
        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        public List<PromoRedemption> PromoRedemptions { get; set; } = new List<PromoRedemption>();

        public List<PromoItem> PromoItems { get; set; } = new List<PromoItem>();

        public Promotion(string promoTitle, string promoDetails, int promoAmount, int promoUses, DateTime availableDateTime, DateTime expirationDateTIme, int businessID)
        {
            this.PromoTitle = promoTitle;
            this.PromoDetails = promoDetails;
            this.PromoAmount = promoAmount;
            this.PromoUses = promoUses;
            this.AvailableDateTime = availableDateTime;
            this.ExpirationDateTime = expirationDateTIme;
            this.BusinessID = businessID;
        }

        public Promotion()
        {
            
        }
    }
}

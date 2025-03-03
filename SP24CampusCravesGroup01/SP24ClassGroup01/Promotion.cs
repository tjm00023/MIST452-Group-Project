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

        // New things to think about adding

        // Discount Amount
        // Discounted Item(s)
        // Available Uses/Claims/ Times this promotion can be claimed
        // Available Date (Maybe user wants to pre-add a promotion to be available by a certain date)
        // Expiration Date

        //Business Foreign Key
        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        public Promotion(string promoTitle, string promoDetails, int businessID)
        {
            this.PromoTitle = promoTitle;
            this.PromoDetails = promoDetails;
            this.BusinessID = businessID;
        }

        public Promotion()
        {
            
        }
    }
}

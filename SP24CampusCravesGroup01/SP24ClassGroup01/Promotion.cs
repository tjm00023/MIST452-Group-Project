using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

        public Promotion(string promoTitle, string promoDetails)
        {
            this.PromoTitle = promoTitle;
            this.PromoDetails = promoDetails;
        }

        public Promotion()
        {
            
        }
    }
}

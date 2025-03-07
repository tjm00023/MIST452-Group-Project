using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;
namespace SP24MVCGroup01.ViewModel
{
    public class PromotionViewModel
    {
        public int? PromoID { get; set; }

        [Required]
        public string PromoTitle { get; set; }

        [Required]
        public string PromoDetails { get; set; }

        public int BusinessID { get; set; }

        [Required]
        public int PromoUses { get; set; }
        [Required]
        public int PromoValue { get; set; }
        [Required]
        public DateTime AvailableDate { get; set; }
        [Required]
        public DateTime ExpireDate { get; set; }
    }
}

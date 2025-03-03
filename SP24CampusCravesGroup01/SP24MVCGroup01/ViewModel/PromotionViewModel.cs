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
    }
}

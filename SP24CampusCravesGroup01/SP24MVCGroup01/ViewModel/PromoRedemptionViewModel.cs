using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class PromoRedemptionViewModel
    {
        [Required]
        public int? PromoID { get; set; }

        [Required]
        public string? Id { get; set; }

        [Required]
        public DateTime ExpirationDate { get; set; }


    }
}

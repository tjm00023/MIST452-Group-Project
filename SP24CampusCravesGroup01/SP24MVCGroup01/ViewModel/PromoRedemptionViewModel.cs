using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class PromoRedemptionViewModel
    {
        [Required]
        public int? PromoID { get; set; }

        [Required]
        public string? GUID { get; set; }


    }
}

using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class BusinessViewModel
    {
        public int? BusinessID { get; set; }

        [Required]
        public string BusinessName { get; set; }

        public int? AID { get; set; }

        [Required]
        public string? Street { get; set; }

        [Required]
        public string? City { get; set; }

        [Required]
        public string? State { get; set; }

        [Required]
        public string? Zip { get; set; }

        [Required]
        public string? Country { get; set; }

        public string? AddressName { get; }
        
        public string? PhoneNumber { get; set; }

        public BusinessType BusinessType { get; set; }
        public CuisineType CuisineType { get; set; }
    }
}


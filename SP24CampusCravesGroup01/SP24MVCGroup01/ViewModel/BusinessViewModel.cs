using Microsoft.AspNetCore.Mvc.Rendering;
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

        //Storing BusinessType and CuisineType in lists in order to select multiple. Currently not working until DB is updated.
        public List<BusinessType> BusinessTypes { get; set; } = new List<BusinessType>();

        public List<CuisineType> CuisineTypes { get; set; } = new List<CuisineType>();
    }
}


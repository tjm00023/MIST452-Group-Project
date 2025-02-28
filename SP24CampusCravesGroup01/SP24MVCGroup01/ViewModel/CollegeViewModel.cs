using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class CollegeViewModel
    {
        public class BusinessViewModel
        {
            public int? CollegeID { get; set; }

            [Required]
            public string CollegeName { get; set; }

            [Required]
            public string CollegeColors { get; set; }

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
        }
    }
}

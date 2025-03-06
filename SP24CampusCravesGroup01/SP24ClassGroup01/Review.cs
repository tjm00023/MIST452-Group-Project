using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }
        [Required]
        public ReviewRating ReviewRating { get; set; }
        [Required]
        public string ReviewMessage { get; set; }
        [Required]
        public DateTime ReviewDateTime { get; set; }

        //Event Foreign Key
        public int? EventID { get; set; }
        [ForeignKey(nameof(EventID))]
        public Event Event { get; set; }

        //Business Foreign key
        public int? BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }
        //Student Foreign key
        [Required]
        public string Id { get; set; }
        [ForeignKey(nameof(Id))]
        public CollegeStudent CollegeStudent { get; set; }

        public Review(ReviewRating rating, string reviewMessage, DateTime reviewDateTime, string id)
        {
            this.ReviewRating = rating;
            this.ReviewMessage = reviewMessage;
            this.ReviewDateTime = reviewDateTime;
            this.Id = id;
        }

        public Review()
        {
            
        }
    }
    public enum ReviewRating
    {
        Five = 5,
        Four = 4,
        Three = 3,
        Two = 2,
        One = 1
    }
}

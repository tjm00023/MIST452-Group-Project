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
        public string Rating { get; set; }
        [Required]
        public string ReviewMessage { get; set; }
        [Required]
        public DateTime ReviewDateTime { get; set; }

        //Event Foreign Key
        public int EventID { get; set; }
        [ForeignKey(nameof(EventID))]
        public Event Event { get; set; }

        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        public Review(string rating, string reviewMessage, DateTime reviewDateTime)
        {
            this.Rating = rating;
            this.ReviewMessage = reviewMessage;
            this.ReviewDateTime = reviewDateTime;
        }

        public Review()
        {
            
        }
    }
}

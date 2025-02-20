using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class PromoRedemption
    {
        [Key]
        public int PromoRedemptionID { get; set; }
        //Student Foreign Key
        [Required]
        public string GUID { get; set; }
        [ForeignKey(nameof(GUID))]
        public CollegeStudent CollegeStudent { get; set; }

        //Promotion Foreign Key
        [Required]
        public int PromoID { get; set; }
        [ForeignKey(nameof(PromoID))]
        public Promotion Promotion { get; set; }

        public PromoRedemption(string guID, int promoID)
        {
            this.GUID = guID;
            this.PromoID = promoID;
        }

        public PromoRedemption()
        {
            
        }
    }
}

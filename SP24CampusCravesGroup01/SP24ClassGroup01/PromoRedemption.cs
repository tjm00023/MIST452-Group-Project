using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class PromoRedemption
    {
        [Key]
        public int PromoRedemptionID { get; set; }
        [Required]
        // When the claimed Promo will expire for an individual user
        public DateTime ExpirationDate { get; set; }
        [Required]
        public bool IsClaimed { get; set; } = false;

        //Student Foreign Key
        [Required]
        public string Id { get; set; }
        [ForeignKey(nameof(Id))]
        public CollegeStudent CollegeStudent { get; set; }

        //Promotion Foreign Key
        [Required]
        public int PromoID { get; set; }
        [ForeignKey(nameof(PromoID))]
        public Promotion Promotion { get; set; }
        
        // Combines the Id (GUID) and PromoID into single "Code"
        public string RedemptionCode
        {
            get
            {
                return this.Id + "-" + this.PromoID.ToString();
            }
        }
        //Stores and gets the Hashed version of the RedemptionCode
        public string HashedRedemptionCode { get; set; }

        public PromoRedemption(DateTime expiration, string id, int promoID)
        {
            this.ExpirationDate = expiration;
            this.Id = id;
            this.PromoID = promoID;
            this.HashedRedemptionCode = GenerateHashedRedemptionCode();
        }

        public PromoRedemption()
        {
            
        }
        // Generates the hashed redemption code
        public string GenerateHashedRedemptionCode()
        {
            string redemptionCode = this.RedemptionCode;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(redemptionCode));
                return Convert.ToBase64String(hashBytes);
            }
        }

        // Method to verify the redemption code (on redemption attempt)
        public bool VerifyRedemptionCode(string inputCode)
        {
            var hashedInputCode = HashRedemptionCode(inputCode);
            return this.HashedRedemptionCode == hashedInputCode;
        }

        // Helper method to hash input code during redemption attempt
        private string HashRedemptionCode(string redemptionCode)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(redemptionCode));
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}

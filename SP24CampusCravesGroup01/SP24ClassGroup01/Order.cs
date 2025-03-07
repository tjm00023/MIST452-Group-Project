using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        [Required]
        public double OrderTotal { get; set; }
        
        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        [Required]
        // Id is GUID but correct
        public string Id { get; set; }
        [ForeignKey(nameof(Id))]
        public CollegeStudent CollegeStudent { get; set; }

        List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public Order(double orderTotal, int businessID, string id)
        {
            this.OrderTotal = orderTotal;
            this.BusinessID = businessID;
            this.Id = id;
        }
        public Order()
        {
            
        }
    }
}

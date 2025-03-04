using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class OrderItem
    {
        [Key]
        public int OrderItemID { get; set; }

        [Required]
        // This is the Price at the time of sale
        public double Price { get; set; }

        [Required]
        public int MenuItemID { get; set; }
        [ForeignKey(nameof(MenuItemID))]
        public MenuItem MenuItem { get; set; }

        [Required]
        public int OrderID { get; set; }
        [ForeignKey(nameof(OrderID))]
        public Order Order { get; set; }

        public OrderItem(double price, int menuItemID, int orderID)
        {
            this.Price = price;
            this.MenuItemID = menuItemID;
            this.OrderID = orderID;
        }
    }
}

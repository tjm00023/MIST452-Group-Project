using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class MenuItem
    {
        [Key] 
        public int MenuItemID { get; set; }

        [Required]
        public MenuItemType MenuItemType { get; set; }

        [Required]
        public string MenuItemName { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public double Price { get; set; }
        
        public int Calories { get; set; }
        
        public byte[]? MenuItemBytes { get; set; }

        public string? MenuItemBase64
        {
            get
            {
                if (MenuItemBytes != null)
                {
                    string base64String = Convert.ToBase64String(this.MenuItemBytes);
                    return $"data:image/png;base64,{base64String}";
                }
                else
                {
                    return null;
                }
            }
        }

        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public List<PromoItem> PromoItems { get; set; } = new List<PromoItem>();

        public MenuItem(MenuItemType menuItemType ,string menuItemName, string description, double price, int businessID)
        {
            this.MenuItemType = menuItemType;
            this.MenuItemName = menuItemName;
            this.Description = description;
            this.Price = price;
            this.BusinessID = businessID;
        }

        public MenuItem()
        {
            
        }
    }
    public enum MenuItemType
    {
        Breakfast,
        Lunch,
        Dinner,
        Appetizer,
        Drink,
        Alcoholic,
        Side,
        Kids,
        Dessert,
        Vegan,
        GlutenFree
    }
}

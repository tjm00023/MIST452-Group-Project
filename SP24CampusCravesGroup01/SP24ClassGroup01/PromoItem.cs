using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class PromoItem
    {
        [Key]
        public int PromoItemID { get; set; }
        [Required]
        public int PromoID { get; set; }
        [ForeignKey(nameof(PromoID))]
        public Promotion Promotion { get; set; }

        [Required]
        public int MenuItemID { get; set; }
        [ForeignKey(nameof(MenuItemID))]
        public MenuItem MenuItem { get; set; }

        public PromoItem(int promoID, int menuItemID)
        {
            this.PromoID = promoID;
            this.MenuItemID = menuItemID;
        }
    }
}

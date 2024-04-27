using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24ClassGroup01
{
    public class Menu
    {
        [Key] 
        public int MenuID { get; set; }

        [Required]
        public string MenuName { get; set; }
        [Required]
        public string MenuBytes { get; set; }

        [Required]
        public int BusinessID { get; set; }
        [ForeignKey(nameof(BusinessID))]
        public Business Business { get; set; }


        public Menu(int menuID, string menuName, string menuBytes, int businessID)
        {
            this.MenuID = menuID;
            this.MenuName = menuName;
            this.MenuBytes = menuBytes;
            this.BusinessID = businessID;
        }

        public Menu()
        {
            
        }
    }
}

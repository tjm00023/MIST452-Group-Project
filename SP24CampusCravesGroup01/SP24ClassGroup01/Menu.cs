using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

        public Menu(string menuName, string menuBytes)
        {
            this.MenuName = menuName;
            this.MenuBytes = menuBytes;
        }

        public Menu()
        {
            
        }
    }
}

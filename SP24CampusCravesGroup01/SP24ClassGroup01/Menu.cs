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
        
        public byte[]? MenuBytes { get; set; }

        public string? MenuBase64
        {
            get
            {
                if (MenuBytes != null)
                {
                    string base64String = Convert.ToBase64String(this.MenuBytes);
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


        public Menu(string menuName, int businessID)
        {
            this.MenuName = menuName;
            this.BusinessID = businessID;
        }

        public Menu()
        {
            
        }
    }
}

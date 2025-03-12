using SP24ClassGroup01;
using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class MenuItemViewModel
    {
        [Required(ErrorMessage ="Menu Name is required")]
        public string MenuItemName { get; set; }
        public int? MenuItemID { get; set; }
        public int BusinessID { get; set; }
        [Required(ErrorMessage = "Menu Picture is required")]
        public IFormFile MenuItemImage { get; set; }
        public string? BusinessName { get; set; }
        public string? MenuItemBase64 { get; set; }
        [Required]
        public double Price { get; set; }
        public string Description { get; set; }
        public MenuItemType MenuItemType { get; set; }

    }
}

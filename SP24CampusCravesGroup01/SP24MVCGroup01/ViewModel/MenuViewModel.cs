using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class MenuViewModel
    {
        [Required(ErrorMessage ="Menu Name is required")]
        public string MenuName { get; set; }
        public int? MenuID { get; set; }
        public int BusinessID { get; set; }
        [Required(ErrorMessage = "Menu Picture is required")]
        public IFormFile MenuImage { get; set; }
        public string? BusinessName { get; set; }
        public string? MenuBase64 { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace SP24MVCGroup01.ViewModel
{
    public class MenuViewModel
    {
        [Required(ErrorMessage ="Menu Name is required")]
        public string MenuName { get; set; }
        [Required(ErrorMessage = "Menu Picture is required")]
        public string MenuBytes { get; set; }

        public int BusinessID { get; set; }

        public IFormFile MenuImage { get; set; }

    }
}

using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IMenuItemRepo
    {
        public int AddMenuItem(MenuItem menuItem);
        MenuItem FindMenuItem(int menuItemID);
        public void DeleteMenuItem(MenuItem menuItem); 
    }
}

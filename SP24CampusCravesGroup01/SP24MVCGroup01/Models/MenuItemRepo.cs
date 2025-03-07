using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class MenuItemRepo : IMenuItemRepo
    {
        private ApplicationDbContext database;

        public MenuItemRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public int AddMenuItem(MenuItem menuItem)
        {
            this.database.MenuItem.Add(menuItem);
            this.database.SaveChanges();
            return menuItem.MenuItemID;
        }

        public void DeleteMenuItem(MenuItem menuItem)
        {
            this.database.MenuItem.Remove(menuItem);
            this.database.SaveChanges();
        }

        public MenuItem FindMenuItem(int menuItemID) 
        {
            return this.database.MenuItem.Find(menuItemID);
        }
    }
}

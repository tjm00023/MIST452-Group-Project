using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class MenuRepo : IMenuRepo
    {

        private ApplicationDbContext database;

        public MenuRepo(ApplicationDbContext dbContext)
        {
            this.database = dbContext;
        }

        public int AddMenuItem(MenuItem menuItem)
        {
            this.database.MenuItem.Add(menuItem);
            this.database.SaveChanges();
            return menu.MenuItemID;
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

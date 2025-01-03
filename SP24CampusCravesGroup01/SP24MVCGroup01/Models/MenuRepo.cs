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

        public int AddMenu(Menu menu)
        {
            this.database.Menu.Add(menu);
            this.database.SaveChanges();
            return menu.MenuID;
        }

        public void DeleteMenu(Menu menu)
        {
            this.database.Menu.Remove(menu);
            this.database.SaveChanges();
        }

        public Menu FindMenu(int Menuid) 
        {
            return this.database.Menu.Find(Menuid);
        }
    }
}

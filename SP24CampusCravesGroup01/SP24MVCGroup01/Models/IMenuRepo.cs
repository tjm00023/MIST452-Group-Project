using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IMenuRepo
    {
        public int AddMenu(MenuItem menu);
        MenuItem FindMenu(int MenuID);
        public void DeleteMenu(MenuItem menu); 
    }
}

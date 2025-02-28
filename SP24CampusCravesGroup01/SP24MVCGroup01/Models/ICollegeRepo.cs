using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface ICollegeRepo
    {
        College FindCollege(int CollegeID);
        public List<College> ListAllColleges();
        public void DeleteCollege(College college);
        public void EditCollege(College college);
        public int AddCollege(College college);
    }
}

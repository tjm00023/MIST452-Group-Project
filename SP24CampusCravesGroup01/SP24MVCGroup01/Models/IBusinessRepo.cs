using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IBusinessRepo
    {
        Business FindBusiness(int businessID);
        public List<Business> ListAllBusiness();
        public void DeleteBusiness(Business business);
        
        public void DeleteBusiness(Business business);
        public void EditBusiness(Business business);
        public int AddBusiness(Business business);
    }
}

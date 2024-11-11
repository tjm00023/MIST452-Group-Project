using SP24ClassGroup01;
using SP24MVCGroup01.Data;

namespace SP24MVCGroup01.Models
{
    public class AddressRepo : IAddressRepo
    {
        private ApplicationDbContext database;
        public AddressRepo(ApplicationDbContext dBContext)
        {
            this.database = dBContext;
        }
        public List<Address> ListAllAddress()
        {
            return this.database.Address.ToList();
        }
        public int AddAddress(Address address)
        {
            this.database.Address.Add(address);
            this.database.SaveChanges();
            return address.AID;
        }
    }
}

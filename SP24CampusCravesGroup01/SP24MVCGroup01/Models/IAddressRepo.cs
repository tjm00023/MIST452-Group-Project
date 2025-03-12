using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IAddressRepo
    {
        public List<Address> ListAllAddress();
        public int AddAddress(Address address);
        Address FindAddress(int addressID);
    }
}

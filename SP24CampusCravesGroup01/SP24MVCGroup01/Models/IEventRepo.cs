using SP24ClassGroup01;

namespace SP24MVCGroup01.Models
{
    public interface IEventRepo
    {
        //Search
        Event FindEvent(int eventID);
        //List All
        public List<Event> ListAllEvents();
        //Delete
        public void DeleteEvent(Event eventObj);
        //Edit
        public void EditEvent(Event eventObj);
        //Add
        public int AddEvent(Event eventObj);
    }
}

using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;
using SP24MVCGroup01.Data; // Ensure correct namespace for Event

namespace SP24MVCGroup01.Models
{
    public class EventRepo : IEventRepo
    {
        private ApplicationDbContext database;

        public EventRepo(ApplicationDbContext dBContext)
        {
            this.database = dBContext;
        }

        public int AddEvent(Event eventObj)
        {
            this.database.Event.Add(eventObj);
            this.database.SaveChanges();
            return eventObj.EventID;
        }

        public void DeleteEvent(Event eventObj)
        {
            this.database.Event.Remove(eventObj);
            this.database.SaveChanges();
        }

        public Event FindEvent(int eventID)
        {
            return this.database.Event
                .Include(e => e.Address)
                .Include(e => e.Schedules)
                .Include(e => e.Business)
                .Include(e => e.College)
                .Include(e => e.Reviews)
                .Where(e => e.EventID == eventID)
                .FirstOrDefault();
        }

        public List<Event> ListAllEvents()
        {
            return this.database.Event
                .Include(e => e.Address)
                .Include(e => e.College)
                .Include(e => e.Business)
                .Select(e => new Event
                {
                    EventID = e.EventID,
                    EventName = e.EventName,
                    CollegeID = e.CollegeID,
                    Address = e.Address,
                    College = e.College,
                    Business = e.Business
                })
                .ToList();
        }

        public void EditEvent(Event eventObj)
        {
            this.database.Event.Update(eventObj);
            this.database.SaveChanges();
        }
    }
}


using Moq;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System.ComponentModel.DataAnnotations;
using SP24ClassGroup01;
using SP24ClassGroup01.ViewModel;


namespace SP24TestGroup01
{
    public class EventTest
    {
        private Mock<IEventRepo> mockEventRepo;
        private Mock<IBusinessRepo> mockBusinessRepo;
        private Mock<IAddressRepo> mockAddressRepo;
        private Mock<IScheduleRepo> mockScheduleRepo;

        private EventController controller;

        public EventTest()
        {
            this.mockEventRepo = new Mock<IEventRepo>();
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();
            this.mockScheduleRepo = new Mock<IScheduleRepo>();

            this.controller = new EventController(
                this.mockEventRepo.Object,
                this.mockBusinessRepo.Object,
                this.mockAddressRepo.Object,
                this.mockScheduleRepo.Object
            );
        }

        [Fact]
        public void ShouldAddEvent()
        {
            // Arrange
            EventViewModel viewModel = new EventViewModel
            {
                EventID = 1,
                EventName = "Test Event",
                EventDetails = "Event Details",
                CollegeID = 1,
                Street = "123 Test St",
                City = "Morgantown",
                State = "WV",
                Zip = "26508",
                Country = "USA",
                Schedules = new List<ScheduleViewModel>
                {
                    new ScheduleViewModel
                    {
                        DayOfWeek = DayOfWeek.Monday,
                        OpenTime = TimeSpan.FromHours(9),
                        CloseTime = TimeSpan.FromHours(17),
                        IsClosed = false
                    }
                }
            };

            // Set up mock repository
            mockEventRepo.Setup(m => m.AddEvent(It.IsAny<Event>())).Verifiable();
            mockBusinessRepo.Setup(m => m.ListAllBusiness()).Returns(new List<Business>());
            mockAddressRepo.Setup(m => m.ListAllAddress()).Returns(new List<Address>());

            // Act
            controller.AddEvent(viewModel);

            // Assert
            mockEventRepo.Verify(m => m.AddEvent(It.IsAny<Event>()), Times.Once);
        }

        [Fact]
        public void ShouldNotAddEventWithoutName()
        {
            // Arrange
            EventViewModel viewModel = new EventViewModel
            {
                EventID = 1,
                EventDetails = "Details",
                StartDate = TimeSpan.FromDays(0),
                EndDate = TimeSpan.FromDays(1),
                CollegeID = 1
            };

            string expectedError = "The EventName field is required.";

            // Act
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            // Assert
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }

        [Fact]
        public void ShouldEditEvent()
        {
            // Arrange
            EventViewModel viewModel = new EventViewModel
            {
                EventID = 1,
                EventName = "Updated Event",
                EventDetails = "Updated Details",
                CollegeID = 1,
                Street = "New Street",
                City = "New City",
                State = "New State",
                Zip = "12345",
                Country = "New Country"
            };

            // Mock the existing event 
            Event oldEvent = new Event
            {
                EventID = 1,
                EventName = "Old Event",
                EventDetails = "Old Details",
                CollegeID = 1,
                Address = new Address { Street = "Old Street", City = "Old City", State = "Old State", Zip = "54321", Country = "Old Country" }
            };

            mockEventRepo.Setup(e => e.FindEvent(viewModel.EventID.Value)).Returns(oldEvent);
            mockEventRepo.Setup(e => e.EditEvent(It.IsAny<Event>())).Verifiable();

            // Act
            controller.EditEvent(viewModel);

            // Assert
            mockEventRepo.Verify(e => e.EditEvent(It.IsAny<Event>()), Times.Once);
            Assert.Equal(viewModel.EventName, oldEvent.EventName);
            Assert.Equal(viewModel.EventDetails, oldEvent.EventDetails);
            Assert.Equal(viewModel.Street, oldEvent.Address.Street);
            Assert.Equal(viewModel.City, oldEvent.Address.City);
            Assert.Equal(viewModel.State, oldEvent.Address.State);
            Assert.Equal(viewModel.Zip, oldEvent.Address.Zip);
            Assert.Equal(viewModel.Country, oldEvent.Address.Country);
        }

        [Fact]
        public void ShouldDeleteEvent()
        {
            // Arrange
            int eventID = 1;
            Event eventObj = new Event
            {
                EventID = eventID,
                EventName = "Test Event"
            };

            mockEventRepo.Setup(m => m.FindEvent(eventID)).Returns(eventObj);

            // Act
            controller.DeleteEvent(eventID);

            // Assert
            mockEventRepo.Verify(m => m.DeleteEvent(eventObj), Times.Once);
        }

        [Fact]
        public void ShouldSearchEventsByEventName()
        {
            // Arrange
            SearchEventViewModel viewModel = new SearchEventViewModel { EventName = "Test Event" };
            List<Event> events = CreateMockEvents();
            List<Event> filteredEvents = events.Where(e => e.EventName.Contains(viewModel.EventName)).ToList();
            int expected = 1;

            // Set up the mock repository
            mockEventRepo.Setup(e => e.ListAllEvents()).Returns(filteredEvents);

            // Act
            controller.SearchEvent(viewModel);

            // Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        private List<Event> CreateMockEvents()
        {
            return new List<Event>
            {
                new Event { EventID = 1, EventName = "Test Event", EventDetails = "Event Details", CollegeID = 1 },
                new Event { EventID = 2, EventName = "Another Event", EventDetails = "Event Details", CollegeID = 2 }
            };
        }
    }
}

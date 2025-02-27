using Moq;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System.ComponentModel.DataAnnotations;
using SP24ClassGroup01;
using SP24MVCGroup01.ViewModel.SP24ClassGroup01.ViewModel;

namespace SP24TestGroup01
{
    public class EventTest
    {
        private Mock<IEventRepo> mockEventRepo;
        private Mock<IBusinessRepo> mockBusinessRepo;
        private Mock<IAddressRepo> mockAddressRepo;

        private EventController controller;

        public EventTest()
        {
            this.mockEventRepo = new Mock<IEventRepo>();
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();

           
            this.controller = new EventController(
                this.mockEventRepo.Object,
                this.mockBusinessRepo.Object,
                this.mockAddressRepo.Object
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
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                CollegeID = 1,
                Street = "123 Test St",
                City = "Morgantown",
                State = "WV",
                Zip = "26508",
                Country = "USA"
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
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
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
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                CollegeID = 1
            };

            Event oldEvent = new Event
            {
                EventID = 1,
                EventName = "Old Event",
                StartDate = DateTime.Today.AddDays(-2),
                EndDate = DateTime.Today.AddDays(-1),
                CollegeID = 1
            };

            mockEventRepo.Setup(e => e.FindEvent(viewModel.EventID.Value)).Returns(oldEvent);

            // Act
            controller.EditEvent(viewModel);

            // Assert
            mockEventRepo.Verify(e => e.EditEvent(It.IsAny<Event>()), Times.Once);
            Assert.Equal(viewModel.EventName, oldEvent.EventName);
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
            int expected = 1;
            mockEventRepo.Setup(e => e.ListAllEvents()).Returns(CreateMockEvents());

            // Act
            controller.SearchEvent(viewModel);

            // Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        private List<Event> CreateMockEvents()
        {
            return new List<Event>
            {
                new Event { EventID = 1, EventName = "Test Event", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1), CollegeID = 1 },
                new Event { EventID = 2, EventName = "Another Event", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1), CollegeID = 2 }
            };
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Moq;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.Models.Controllers;
using SP24MVCGroup01.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24TestGroup01
{
    public class ScheduleTest
    {
        private Mock<IScheduleRepo> mockScheduleRepo;
        private ScheduleController controller;

        public ScheduleTest()
        {
            this.mockScheduleRepo = new Mock<IScheduleRepo>();
            this.controller = new ScheduleController(this.mockScheduleRepo.Object);
        }

        [Fact]
        public void ShouldEditSchedule()
        {
            //Arrange
            ScheduleViewModel viewModel = new ScheduleViewModel();
            viewModel.OpenTime = new TimeSpan(1, 0, 0);
            viewModel.CloseTime = new TimeSpan(11, 0, 0);
            viewModel.IsClosed = false;
            viewModel.ScheduleID = 1;
            viewModel.BusinessID = 1;

            Schedule oldSchedule = new Schedule(DayOfWeek.Sunday, new TimeSpan(9, 0, 0), new TimeSpan(5, 0, 0), Schedule.ScheduleType.Business);
            oldSchedule.ScheduleID = 1;
            oldSchedule.BusinessID = 1;
            this.mockScheduleRepo.Setup(m => m.FindSchedule(oldSchedule.ScheduleID)).Returns(oldSchedule);

            //Act
            this.controller.EditSchedule(viewModel);

            //Assert
            this.mockScheduleRepo.Verify(b => b.EditSchedule(It.IsAny<Schedule>()), Times.Once);
            Assert.Equal(viewModel.BusinessID, oldSchedule.BusinessID);
            Assert.Equal(viewModel.OpenTime, oldSchedule.OpenTime);
            Assert.Equal(viewModel.CloseTime, oldSchedule.CloseTime);
            Assert.Equal(viewModel.IsClosed, oldSchedule.IsClosed);
        }

        [Fact]
        public void ShouldFailIfOpenTimeIsAfterCloseTime()
        {
            // Arrange
            ScheduleViewModel viewModel = new ScheduleViewModel();
            viewModel.ScheduleID = 1;
            viewModel.BusinessID = 1;
            viewModel.OpenTime = new TimeSpan(15, 0, 0);  // 3:00 PM
            viewModel.CloseTime = new TimeSpan(12, 0, 0); // 12:00 PM (earlier than OpenTime)
            viewModel.IsClosed = false;

            Schedule mockSchedule = new Schedule();
            mockSchedule.DayOfWeek = DayOfWeek.Monday;
            mockSchedule.OpenTime = new TimeSpan(10, 0, 0);
            mockSchedule.CloseTime = new TimeSpan(18, 0, 0);
            mockSchedule.Type = Schedule.ScheduleType.Business;
            this.mockScheduleRepo.Setup(m => m.FindSchedule(viewModel.ScheduleID.Value)).Returns(mockSchedule); 

            // Act
            this.controller.EditSchedule(viewModel);

            // Assert
            Assert.False(controller.ModelState.IsValid);
            // .equal uses string expected and string actual, and reads the error message from the controller
            Assert.Contains("Open Time must be earlier than Close Time.", controller.ModelState["OpenTime"].Errors[0].ErrorMessage);
        }

        [Fact]
        public void ShouldFailIfScheduleBelongsToNeitherBusinessNorEvent()
        {
            // Arrange
            ScheduleViewModel viewModel = new ScheduleViewModel();
            viewModel.ScheduleID = 1;
            viewModel.BusinessID = null; // No Business
            viewModel.EventID = null;   // No Event 
            viewModel.OpenTime = new TimeSpan(9, 0, 0);
            viewModel.CloseTime = new TimeSpan(17, 0, 0);
            viewModel.IsClosed = false;

            Schedule mockSchedule = new Schedule();
            mockSchedule.DayOfWeek = DayOfWeek.Tuesday;
            mockSchedule.OpenTime = new TimeSpan(10, 0, 0);
            mockSchedule.CloseTime = new TimeSpan(18, 0, 0);
            mockSchedule.Type = Schedule.ScheduleType.Business;
            this.mockScheduleRepo.Setup(m => m.FindSchedule(viewModel.ScheduleID.Value)).Returns(mockSchedule);

            // Act
            this.controller.EditSchedule(viewModel);

            // Assert
            Assert.False(controller.ModelState.IsValid);
            // .equal uses string expected and string actual, and reads the error message from the controller
            Assert.Contains("A schedule must belong to either a Business or an Event.", controller.ModelState[""].Errors[0].ErrorMessage);
        }

        [Fact]
        public void ShouldFailIfScheduleBelongsToBothBusinessAndEvent()
        {
            // Arrange
            ScheduleViewModel viewModel = new ScheduleViewModel();
            viewModel.ScheduleID = 1;
            viewModel.BusinessID = 1;  // Business Assigned
            viewModel.EventID = 1;    // Event Also Assigned 
            viewModel.OpenTime = new TimeSpan(9, 0, 0);
            viewModel.CloseTime = new TimeSpan(17, 0, 0);
            viewModel.IsClosed = false;

            Schedule mockSchedule = new Schedule();
            mockSchedule.DayOfWeek = DayOfWeek.Tuesday;
            mockSchedule.OpenTime = new TimeSpan(10, 0, 0);
            mockSchedule.CloseTime = new TimeSpan(18, 0, 0);
            mockSchedule.Type = Schedule.ScheduleType.Business;
            this.mockScheduleRepo.Setup(m => m.FindSchedule(viewModel.ScheduleID.Value)).Returns(mockSchedule);

            // Act
            this.controller.EditSchedule(viewModel);

            // Assert
            Assert.False(controller.ModelState.IsValid);
            // .equal uses string expected and string actual, and reads the error message from the controller
            Assert.Equal("A schedule cannot belong to both a Business and an Event.", controller.ModelState[""].Errors[0].ErrorMessage);
        }
    }
}

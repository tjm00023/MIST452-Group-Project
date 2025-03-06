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
            this.mockScheduleRepo.Setup(b => b.FindSchedule(oldSchedule.ScheduleID)).Returns(oldSchedule);

            //Act
            this.controller.EditSchedule(viewModel);


            //Assert
            this.mockScheduleRepo.Verify(b => b.EditSchedule(It.IsAny<Schedule>()), Times.Once);
            Assert.Equal(viewModel.BusinessID, oldSchedule.BusinessID);
            Assert.Equal(viewModel.OpenTime, oldSchedule.OpenTime);
            Assert.Equal(viewModel.CloseTime, oldSchedule.CloseTime);
            Assert.Equal(viewModel.IsClosed, oldSchedule.IsClosed);

        }
    }
}

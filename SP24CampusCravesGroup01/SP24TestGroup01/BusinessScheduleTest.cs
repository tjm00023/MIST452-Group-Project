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
    public class BusinessScheduleTest
    {
        private Mock<IBusinessScheduleRepo> mockBusinessScheduleRepo;
        private BusinessScheduleController controller;

        public BusinessScheduleTest()
        {
            this.mockBusinessScheduleRepo = new Mock<IBusinessScheduleRepo>();
            this.controller = new BusinessScheduleController(this.mockBusinessScheduleRepo.Object);
        }

        [Fact]
        public void ShouldEditBusinessSchedule()
        {
            //Arrange
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();
            viewModel.OpenTime = new TimeSpan(1, 0, 0);
            viewModel.CloseTime = new TimeSpan(11, 0, 0);
            viewModel.IsClosed = false;
            viewModel.BSID = 1;
            viewModel.BusinessID = 1;

            BusinessSchedule oldSchedule = new BusinessSchedule(DayOfWeek.Sunday, new TimeSpan(9, 0, 0), new TimeSpan(5, 0, 0), 1);
            oldSchedule.BSID = 1;
            this.mockBusinessScheduleRepo.Setup(b => b.FindBusinessSchedule(oldSchedule.BSID)).Returns(oldSchedule);

            //Act
            this.controller.EditBusinessSchedule(viewModel);


            //Assert
            this.mockBusinessScheduleRepo.Verify(b => b.EditBusinessSchedule(It.IsAny<BusinessSchedule>()), Times.Once);
            Assert.Equal(viewModel.BusinessID, oldSchedule.BusinessID);
            Assert.Equal(viewModel.OpenTime, oldSchedule.OpenTime);
            Assert.Equal(viewModel.CloseTime, oldSchedule.CloseTime);
            Assert.Equal(viewModel.IsClosed, oldSchedule.IsClosed);

        }
    }
}

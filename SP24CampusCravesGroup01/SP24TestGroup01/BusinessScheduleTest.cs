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
        public void ShouldEditExistingShift()
        {
            // Arrange: create a BusinessScheduleViewModel that represents Sunday for BusinessID = 1,
            // with one shift that we intend to update
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();
            viewModel.BusinessID = 1;
            viewModel.DayOfWeek = DayOfWeek.Sunday;
            viewModel.Shifts = new List<ShiftViewModel>();
            //add a shift to the view model
            ShiftViewModel shiftViewModel = new ShiftViewModel();
            shiftViewModel.BSID = 1;
            shiftViewModel.OpenTime = new TimeSpan(1, 0, 0);
            shiftViewModel.CloseTime = new TimeSpan(11, 0, 0);
            shiftViewModel.IsClosed = false;
            shiftViewModel.IsDeleted = false;
            viewModel.Shifts.Add(shiftViewModel);
            // Create an existing BusinessSchedule entity that simulates what is in the database
            // Note: Although BSID is 1, its existing open / close times are different
            BusinessSchedule oldSchedule = new BusinessSchedule();
            oldSchedule.DayOfWeek = DayOfWeek.Sunday;
            oldSchedule.OpenTime = new TimeSpan(9, 0, 0);
            oldSchedule.CloseTime = new TimeSpan(17, 0, 0);
            oldSchedule.BSID = 1;
            oldSchedule.IsClosed = false;

            // Setup the repository to return the existing schedule for BSID = 1
            this.mockBusinessScheduleRepo.Setup(b => b.FindBusinessSchedule(1)).Returns(oldSchedule);

            // Act: Call the POST action for editing the day's schedule
            IActionResult result = this.controller.EditBusinessSchedule(viewModel);

            // Assert:
            // Verify that the repository's edit method was called exactly once
            this.mockBusinessScheduleRepo.Verify(b => b.EditBusinessSchedule(It.IsAny<BusinessSchedule>()), Times.Once);

            // Verify that the old schedule's open and close times have been updated
            Assert.Equal(viewModel.Shifts[0].OpenTime, oldSchedule.OpenTime);
            Assert.Equal(viewModel.Shifts[0].CloseTime, oldSchedule.CloseTime);
            Assert.Equal(viewModel.Shifts[0].IsClosed, oldSchedule.IsClosed);
        }

        [Fact]
        public void ShouldAddNewShift()
        {
            // Arrange: Create a view model for Sunday with one new shift (no BSID) and not marked as deleted
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();

            viewModel.BusinessID = 8;
            viewModel.DayOfWeek = DayOfWeek.Sunday;
            viewModel.Shifts = new List<ShiftViewModel>();

            ShiftViewModel shiftViewModel = new ShiftViewModel();
            shiftViewModel.BSID = null;
            shiftViewModel.OpenTime = new TimeSpan(15, 0, 0);
            shiftViewModel.CloseTime = new TimeSpan(18, 0, 0);
            shiftViewModel.IsClosed = false;
            shiftViewModel.IsDeleted = false;
            viewModel.Shifts.Add(shiftViewModel);
            // Act:
            // Call the POST action.
            IActionResult result = controller.EditBusinessSchedule(viewModel);

            // Assert:
            // Verify that the repository's Add method was called once
            mockBusinessScheduleRepo.Verify(repo => repo.AddBusinessSchedule(It.IsAny<BusinessSchedule>()), Times.Once);
        }

        [Fact]
        public void ShouldDeleteShift()
        {
            // Arrange: Create a view model for Sunday with one shift that exists (BSID provided) and is marked as deleted
            BusinessScheduleViewModel viewModel = new BusinessScheduleViewModel();

            viewModel.BusinessID = 8;
            viewModel.DayOfWeek = DayOfWeek.Sunday;
            viewModel.Shifts = new List<ShiftViewModel>();

            ShiftViewModel shiftViewModelToDelete = new ShiftViewModel();

            shiftViewModelToDelete.BSID = 51;
            shiftViewModelToDelete.OpenTime = new TimeSpan(11, 30, 0);
            shiftViewModelToDelete.CloseTime = new TimeSpan(14, 30, 0);
            shiftViewModelToDelete.IsClosed = false;
            shiftViewModelToDelete.IsDeleted = true;
            viewModel.Shifts.Add(shiftViewModelToDelete);

            ShiftViewModel shiftViewModelToKeep = new ShiftViewModel();

            shiftViewModelToKeep.BSID = 52;
            shiftViewModelToKeep.OpenTime = new TimeSpan(12, 30, 0);
            shiftViewModelToKeep.CloseTime = new TimeSpan(15, 30, 0);
            shiftViewModelToKeep.IsClosed = false;
            shiftViewModelToKeep.IsDeleted = false;
            viewModel.Shifts.Add(shiftViewModelToKeep);

            // Setup repo to return a valid business schedule for deletion
            BusinessSchedule existingSchedule = new BusinessSchedule();

            existingSchedule.BSID = 51;
            existingSchedule.DayOfWeek = DayOfWeek.Sunday;
            existingSchedule.OpenTime = new TimeSpan(11, 30, 0);
            existingSchedule.CloseTime = new TimeSpan(14, 30, 0);
            existingSchedule.IsClosed = false;

            mockBusinessScheduleRepo.Setup(repo => repo.FindBusinessSchedule(51)).Returns(existingSchedule);

            // Act: Call the POST action.
            IActionResult result = controller.EditBusinessSchedule(viewModel);

            // Assert: Verify that the repository's Delete method was called with BSID = 51
            mockBusinessScheduleRepo.Verify(repo => repo.DeleteBusinessSchedule(51), Times.Once);
            // Also ensure that neither an update nor an add occurs for this shift
            mockBusinessScheduleRepo.Verify(repo => repo.EditBusinessSchedule(It.IsAny<BusinessSchedule>()), Times.Never);
            mockBusinessScheduleRepo.Verify(repo => repo.AddBusinessSchedule(It.IsAny<BusinessSchedule>()), Times.Never);
        }
    }
}

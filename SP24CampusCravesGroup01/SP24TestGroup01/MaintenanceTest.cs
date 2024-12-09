using Microsoft.AspNetCore.Mvc;
using SP24ClassGroup01;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using System.Numerics;
using SP24MVCGroup01.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace SP24TestGroup01
{
    public class MaintenanceTest
    {
        private Mock<IMaintenanceRepo> mockMaintenanceRepo;
        private Mock<IAppUserRepo> mockAppUserRepo;
        private MaintenanceController controller;
        private IEnumerable<object>? expectedError;

        public MaintenanceTest()
        {
            this.mockAppUserRepo = new Mock<IAppUserRepo>();
            this.mockMaintenanceRepo = new Mock<IMaintenanceRepo>();
            this.controller = new MaintenanceController(this.mockMaintenanceRepo.Object, this.mockAppUserRepo.Object);
        }



        //TDD - Test Driven Development 
        [Fact]
        public void ShouldListAllMaintenances()
        {
            //AAA Approach
            //Arrange - Setup 

            List<Maintenance> maintenances = CreateMockMaintenances();
            this.mockMaintenanceRepo.Setup(m => m.ListAllMaintenance()).Returns(maintenances);

            //Act - Calling the functionality
            ViewResult result = this.controller.ListAllMaintenance() as ViewResult;
            MaintenanceViewModel resultMaintenances = result.Model as MaintenanceViewModel;

            //Assert - Compare Expected vs Actual
            
            Assert.Equal(maintenances.Count, resultMaintenances.Maintenances.Count);
        }
        [Fact]
        public void ShouldShowUpcomingMaintenance()
        {
            //Arrange
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            List<Maintenance> maintenances = CreateMockMaintenances();
            this.mockMaintenanceRepo.Setup(m => m.ListAllMaintenance()).Returns(maintenances);
            viewModel.UpcomingMaintenance = true;   
            //Act
            this.controller.ListAllMaintenance(viewModel);


            //Assert
            Assert.Equal(1, viewModel.Maintenances.Count);
        }


        public List<Maintenance> CreateMockMaintenances()
        {
            List<Maintenance> maintenances = new List<Maintenance>();

            Maintenance maintenance = new Maintenance( new DateTime(2024, 10, 12, 6, 24, 0),new DateTime(2024, 11, 13, 5, 20, 0), "1");
            maintenances.Add(maintenance);

            maintenance = new Maintenance(new DateTime(2025, 9, 7, 6, 25, 0), new DateTime(2025, 5, 29, 8, 30, 0), "1");

            maintenances.Add(maintenance);


            return maintenances;
        }

        [Fact]
        public void ShouldAddMaintenances()
        {
            //AAA Aproach
            //Arange - Setup 
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            viewModel.StartDate = new DateTime(2024, 10, 10);
            viewModel.EndDate = new DateTime(2024, 5, 29);
            viewModel.UpcomingMaintenance = true;
            //Act - Calling the functionality
            this.controller.AddMaintenance(viewModel);

            //Assert - Compare Expected vs Actual

            this.mockMaintenanceRepo.Verify(m => m.AddMaintenance(It.IsAny<Maintenance>()), Times.Once);
        }

        [Fact]
        public void ShouldNotAddMaintenance()
        {
            //Arrange
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            viewModel.StartDate = new DateTime(2024, 10, 10);
            //viewModel.Id = "5fd30bbd-2954-4256-81d6-4b8d3b820b19";
            viewModel.UpcomingMaintenance = true;
            string expectedError = "The EndDate field is required.";

            //Act
            //this.controller.AddFlight(viewModel);
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            //this.mockFlightRepo.Verify(m => m.AddFlight(It.IsAny<Flight>()), Times.Never());
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);

        }
        [Fact]
        public void ShouldEditMaintenance()
        {
            //Arrange
            MaintenanceViewModel viewModel = new MaintenanceViewModel();
            viewModel.StartDate = new DateTime(2024, 10, 10, 9, 0, 0);
            viewModel.EndDate = new DateTime(2024,10,10,10,0,0);
            //viewModel.Id = "1";
            viewModel.MID = 1;
            this.mockMaintenanceRepo.Setup(m => m.ListAllMaintenance()).Returns(CreateMockMaintenances());


            Maintenance oldmaintenance = new Maintenance(new DateTime(2024, 10, 10, 8, 0, 0), new DateTime(2024, 10, 10, 10, 0, 0), "1");
            oldmaintenance.MID = 1;
            this.mockMaintenanceRepo.Setup(m => m.FindMaintenance(oldmaintenance.MID)).Returns(oldmaintenance);
            //Act
            this.controller.EditMaintenance(viewModel);

            //Assert
            this.mockMaintenanceRepo.Verify(m => m.EditMaintenance(It.IsAny<Maintenance>()), Times.Once);
            Assert.Equal(viewModel.StartDate, oldmaintenance.StartDate);
            Assert.Equal(viewModel.EndDate, oldmaintenance.EndDate);
            //Assert.Equal(viewModel.Id, oldmaintenance.Id);
        }
       

    }
}

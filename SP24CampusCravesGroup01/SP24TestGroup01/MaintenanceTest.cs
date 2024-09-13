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

namespace SP24TestGroup01
{
    public class MaintenanceTest
    {
        private Mock<IMaintenanceRepo> mockMaintenanceRepo;
        private MaintenanceController controller;

        public MaintenanceTest()
        {
            this.mockMaintenanceRepo = new Mock<IMaintenanceRepo>();
            this.controller = new MaintenanceController(this.mockMaintenanceRepo.Object);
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
            List<Maintenance> resultMaintenances = result.Model as List<Maintenance>;

            //Assert - Compare Expected vs Actual

            Assert.Equal(maintenances.Count, resultMaintenances.Count);

        }

        public void ShouldNotListAllMaintenances()
        {

        }


        public List<Maintenance> CreateMockMaintenances()
        {
            List<Maintenance> maintenances = new List<Maintenance>();

            Maintenance maintenance = new Maintenance( new DateTime(2024, 10, 12, 6, 24, 0),new DateTime(2024, 11, 13, 5, 20, 0), "1", true);
            maintenances.Add(maintenance);

            maintenance = new Maintenance(new DateTime(2024, 9, 7, 6, 25, 0), new DateTime(2024, 5, 29, 8, 30, 0), "1", true);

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
            viewModel.Id = "";
            viewModel.UpcomingMaintenance = true;




            //Act - Calling the functionality
            this.controller.AddMaintenance(viewModel);

            //Assert - Compare Expected vs Actual

            this.mockMaintenanceRepo.Verify(m => m.AddMaintenance(It.IsAny<Maintenance>()), Times.Once);

        }


    }
}

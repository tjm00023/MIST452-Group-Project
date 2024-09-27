using Microsoft.AspNetCore.Mvc;
using Moq;
using SP24ClassGroup01;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SP24TestGroup01
{
    public class BusinessTest
    {
        private Mock<IBusinessRepo> mockBusinessRepo;
        private Mock<IAddressRepo> mockAddressRepo;
        private BusinessController controller;

        public BusinessTest()
        {
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();
             this.controller = new BusinessController(this.mockBusinessRepo.Object, this.mockAddressRepo.Object);
        }

        //TDD - Test Driven Development 
        [Fact]
        public void ShouldSearchBusinessesByBusinessName()
        {
            //AAA
            //Arrange
                SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
                viewModel.BusinessName = " TestBusiness1 ";
                int expected = 1;
                this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());
            
            //Act

                this.controller.SearchBusinesses(viewModel);
            //Assert

                Assert.Equal(expected, viewModel.SearchResult.Count);

        }

        [Fact]
        public void ShouldSearchBusinessesByAddressName()
        {
            //AAA
            //Arrange
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            viewModel.AddressName = " TeSt ";
            int expected = 1;
            this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());
            //Act
            this.controller.SearchBusinesses(viewModel);
            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);

        }
        public List<Business> CreateMockBusiness()
        {
            List<Business> businessLists = new List<Business>();

            Business businessList = new Business("TestBusiness1", 1);
            businessList.BusinessID = 1;
            Address address = new Address("123", "Test", "test", "12345", "TEST");
            businessList.Address = address;
            businessLists.Add(businessList);

            businessList = new Business("TestBusiness2", 2);
            businessList.BusinessID = 2;
            address = new Address("123", "unit", "unit", "12345", "UNIT");
            businessList.Address = address;
            businessLists.Add(businessList);

            return businessLists;
        }

        [Fact]
        public void ShouldAddBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.DepartureAirportID = 1;
            viewModel.ArrivalAirportID = 2;
            viewModel.DepartureDateTime = new DateTime(2024, 10, 10, 9, 0, 0);
            viewModel.ArrivalDateTime = new DateTime(2024, 10, 10, 10, 0, 0);
            viewModel.Price = 100m;
            viewModel.PlaneID = 3;
            this.mockFlightRepo.Setup(m => m.ListAllFlights()).Returns
                (CreateMockFlights());
            this.mockAirportRepo.Setup(m => m.ListAllAirports()).Returns(new
                List<Airport>());
            this.mockAirlineRepo.Setup(m => m.ListAllAirlines()).Returns(new
                List<Airline>());
            this.mockPlaneRepo.Setup(m => m.ListAllPlanes()).Returns(new List<Plane>
                ());
            Flight newFlight = null;
            this.mockFlightRepo.Setup(m => m.AddFlight(It.IsAny<Flight>())).Returns
                (1).Callback<Flight>(f => newFlight = f);

            //Act
            this.controller.AddFlight(viewModel);

            //Assert
            this.mockFlightRepo.Verify(m => m.AddFlight(It.IsAny<Flight>()),
                Times.Once);
            //Assert.NotNull(newFlight);
            Assert.Equal(viewModel.DepartureAirportID, newFlight.DepartureAirportID);
            Assert.Equal(viewModel.ArrivalAirportID, newFlight.ArrivalAirportID);
            Assert.Equal(viewModel.PlaneID, newFlight.PlaneID);
            Assert.Equal(viewModel.DepartureDateTime, newFlight.DepartureDateTime);
            Assert.Equal(viewModel.ArrivalDateTime, newFlight.EstimatedArrivalDateTime);
            Assert.Equal(viewModel.Price, newFlight.Price);
        }

        [Fact]
        public void ShouldNotAddEditFlight()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.ArrivalAirportID = 2;
            viewModel.DepartureDateTime = new DateTime(2024, 10, 10, 9, 0, 0);
            viewModel.ArrivalDateTime = new DateTime(2024, 10, 10, 10, 0, 0);
            viewModel.Price = 100m;
            viewModel.PlaneID = 3;
            string expectedError = "The DepartureAirportID field is required.";

            //Act
            //this.controller.AddFlight(viewModel);
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel),
                result);

            //Assert
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }
    }
}

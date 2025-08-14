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
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SP24TestGroup01
{
    public class BusinessTest
    {
        private Mock<IBusinessRepo> mockBusinessRepo;
        private Mock<IAppUserRepo> mockAppUserRepo;
        private Mock<IAddressRepo> mockAddressRepo;
        private Mock<IScheduleRepo> mockBusinessScheduleRepo;

        private BusinessController controller;

        public BusinessTest()
        {
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.mockAppUserRepo = new Mock<IAppUserRepo>();
            this.mockBusinessScheduleRepo = new Mock<IScheduleRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();
            this.controller = new BusinessController(this.mockBusinessRepo.Object, this.mockAddressRepo.Object, this.mockBusinessScheduleRepo.Object, this.mockAppUserRepo.Object);
        }


        //TDD - Test Driven Development 
        [Fact]
        public void ShouldSearchBusinessesByBusinessName()
        {
            //AAA
            //Arrange
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            viewModel.BusinessName = "TestBusiness1";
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
            viewModel.AddressName = " BeEc ";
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
            Address address = new Address("1 Beechurst Ave", "Morgantown", "WV", "26505", "USA");
            Business businessList = new Business("TestBusiness1", "123-123-1234", BusinessType.Restaurant, CuisineType.Italian, address.AID);
            businessList.Address = address;
            businessList.BusinessID = 1;
            businessLists.Add(businessList);

            address = new Address("1 High St", "Morgantown", "WV", "26505", "USA");
            businessList = new Business("TestBusiness2", "123-123-1234", BusinessType.Bar, CuisineType.American, address.AID);
            businessList.Address = address;
            businessList.BusinessID = 2;
            businessLists.Add(businessList);

            return businessLists;
        }


        [Fact]
        public void ShouldDeleteBusiness()
        {
            //Arrange

            //int businessID = 1;
            Address address = new Address("1 Beechurst Ave", "Morgantown", "WV", "26505", "USA");
            Business business = new Business("TestBusiness", "123-123-1234", BusinessType.Restaurant, CuisineType.Italian, address.AID);
            business.BusinessID = 1;
            this.mockBusinessRepo.Setup(m => m.FindBusiness(business.BusinessID)).Returns(business);

            //Act
            this.controller.DeleteBusiness(business.BusinessID);

            //Assert
            this.mockBusinessRepo.Verify(m => m.DeleteBusiness(business), Times.Once);
        }


        [Fact]
        public void ShouldAddBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.BusinessID = 1;
            viewModel.BusinessName = "Test";
            viewModel.AID = 1;
            viewModel.Street = "400 Beechurst Ave";
            viewModel.City = "Morgantown";
            viewModel.State = "WV";
            viewModel.Zip = "26505";
            viewModel.Country = "USA";

            //Act
            this.controller.AddBusiness(viewModel);

            //Assert
            this.mockBusinessRepo.Verify(m => m.AddBusiness(It.IsAny<Business>()), Times.Once);
        }


        [Fact]
        public void ShouldNotAddEditBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.BusinessID = 1;
            //Commented out to test
            //viewModel.BusinessName = "Test";
            viewModel.AID = 1;
            viewModel.Street = "Test";
            viewModel.City = "Test";
            viewModel.State = "Test";
            viewModel.Zip = "Test";
            viewModel.Country = "Test";
            string expectedError = "The BusinessName field is required.";

            //Act
            //this.controller.AddBusiness(viewModel);
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }


        [Fact]
        public void ShouldEditBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.BusinessID = 1;
            viewModel.BusinessName = "Test1";
            viewModel.AID = 1;
            viewModel.Street = "1 Beechurst Ave";
            viewModel.City = "Morgantown";
            viewModel.State = "WV";
            viewModel.Zip = "26505";
            viewModel.Country = "USA";
            viewModel.PhoneNumber = "123-123-1234";
            //viewModel.BusinessType = BusinessType.Restaurant;
            //viewModel.CuisineType = CuisineType.American;
            this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());

            Address address = new Address("1 Beechurst Ave", "Morgantown", "WV", "26505", "USA");
            Business oldBusiness = new Business("Test", "123-123-1234", BusinessType.Restaurant, CuisineType.Italian, address.AID);
            oldBusiness.AID = 1;
            oldBusiness.BusinessID = 1;
            oldBusiness.Address = address;

            this.mockBusinessRepo.Setup(b => b.FindBusiness(oldBusiness.BusinessID)).Returns(oldBusiness);

            //Act
            this.controller.EditBusiness(viewModel);

            //Assert
            this.mockBusinessRepo.Verify(b => b.EditBusiness(It.IsAny<Business>()), Times.Once);

            //Assert.NotNull(newBusiness);
            //Assert.Equal(viewModel.BusinessID, oldBusiness.BusinessID);
            Assert.Equal(viewModel.BusinessName, oldBusiness.BusinessName);
            Assert.Equal(viewModel.Street, oldBusiness.Address.Street);
            Assert.Equal(viewModel.City, oldBusiness.Address.City);
            Assert.Equal(viewModel.State, oldBusiness.Address.State);
            Assert.Equal(viewModel.Zip, oldBusiness.Address.Zip);
            Assert.Equal(viewModel.Country, oldBusiness.Address.Country);
        }
    }
}

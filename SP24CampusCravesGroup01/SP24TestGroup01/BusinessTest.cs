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
                this.mockMenuRepo.Setup(m => m.ListAllMenus()).Returns(CreateMockMenu());
                this.mockScheduleRepo.Setup(s => s.ListAllSchedules()).Returns(CreateMockSchedule());
                this.mockAdminRepo.Setup(a => a.ListAllAdmins()).Returns(CreateMockAdmin());
            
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
            Address address = new Address("Beechurst Ave", "Morgantown", "WV", "26505", "USA");
            businessList.Address = address;
            businessLists.Add(businessList);

            businessList = new Business("TestBusiness2", 2);
            businessList.BusinessID = 2;
            address = new Address("Chestnut St", "Pittsburgh", "PA", "15106", "USA");
            businessList.Address = address;
            businessLists.Add(businessList);

            return businessLists;
        }

        [Fact]
        public void ShouldAddBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.BusinessID = 1;
            viewModel.BusinessName = 1;
            viewModel.Menu = ;
            viewModel.BusinessSchedule = ;
            viewModel.BusinessAdmin = ;
            viewModel.Address = ;
            this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());
            this.mockMenuRepo.Setup(m => m.ListAllMenus()).Returns(CreateMockMenu());
            this.mockScheduleRepo.Setup(s => s.ListAllSchedules()).Returns(CreateMockSchedule());
            this.mockAdminRepo.Setup(a => a.ListAllAdmins()).Returns(CreateMockAdmin());
            Business newBusiness = null;
            this.mockBusinessRepo.Setup(m => m.AddBusiness(It.IsAny<Business>())).Returns(1).Callback<Business>(b => newBusiness = b);

            //Act
            this.controller.AddBusiness(viewModel);

            //Assert
            this.mockBusinessRepo.Verify(m => m.AddBusiness(It.IsAny<Business>()), Times.Once);
            //Assert.NotNull(newBusiness);
            Assert.Equal(viewModel.BusinessID, newBusiness.BusinessID);
            Assert.Equal(viewModel.BusinessName, newBusiness.BusinessName);
            Assert.Equal(viewModel.Menu, newBusiness.Menu);
            Assert.Equal(viewModel.BusinessSchedule, newBusiness.BusinessSchedule);
            Assert.Equal(viewModel.BusinessAdmin, newBusiness.BusinessAdmin);
        }

        [Fact]
        public void ShouldNotAddEditBusiness()
        {
            //Arrange
            BusinessViewModel viewModel = new BusinessViewModel();
            viewModel.BusinessID = 1;
            viewModel.BusinessName = 1;
            viewModel.Menu = ;
            viewModel.BusinessSchedule = ;
            viewModel.BusinessAdmin = ;
            viewModel.Address = ;
            string expectedError = "The BusinessID field is required.";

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
            viewModel.BusinessName = 1;
            viewModel.Menu = ;
            viewModel.BusinessSchedule = ;
            viewModel.BusinessAdmin = ;
            viewModel.Address = ;
            this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());
            this.mockMenuRepo.Setup(m => m.ListAllMenus()).Returns(CreateMockMenu());
            this.mockScheduleRepo.Setup(s => s.ListAllSchedules()).Returns(CreateMockSchedule());
            this.mockAdminRepo.Setup(a => a.ListAllAdmins()).Returns(CreateMockAdmin());

            Business oldBusiness = new Business(new DateTime(2024, 9, 9, 10, 0, 0), new DateTime(2024, 9, 9, 11, 0, 0), 10m, 100, 100, 200);
            oldBusiness.BusinessID = 1;
            this.mockBusinessRepo.Setup(m => m.FindBusiness(oldBusiness.BusinessID)).Returns(oldBusiness);

            //Act
            this.controller.EditBusiness(viewModel);

            //Assert
            this.mockBusinessRepo.Verify(m => m.EditBusiness(It.IsAny<Business>()), Times.Once);

            //Assert.NotNull(newBusiness);
            Assert.Equal(viewModel.BusinessID, oldBusiness.BusinessID);
            Assert.Equal(viewModel.BusinessName, oldBusiness.BusinessName);
            Assert.Equal(viewModel.Menu, oldBusiness.Menu);
            Assert.Equal(viewModel.BusinessSchedule, oldBusiness.BusinessSchedule);
            Assert.Equal(viewModel.BusinessAdmin, oldBusiness.BusinessAdmin);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Moq;
using SP24ClassGroup01;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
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
        public void ShouldDeleteBusiness()
        {
            //Arrange
            int businessID = 1;
            Business business = new Business("TestBusiness1", 2);
            business.BusinessID = 1;
            this.mockBusinessRepo.Setup(m => m.FindBusiness(business.BusinessID)).Returns(business);
            //Act
            this.controller.DeleteBusiness(business.BusinessID);


            //Assert
            this.mockBusinessRepo.Verify(m=> m.DeleteBusiness(business), Times.Once); 
        }
    }
}

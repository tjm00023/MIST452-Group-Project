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
        private BusinessController controller;

        public BusinessTest()
        {
             this.mockBusinessRepo = new Mock<IBusinessRepo>();
             this.controller = new BusinessController(this.mockBusinessRepo.Object);
        }

        //TDD - Test Driven Development 
        [Fact]
        public void ShouldSearchBusinessesByBusinessID()
        {
            //AAA
            //Arrange
                SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
                viewModel.BusinessID = 1;
                int expected = 1;
                this.mockBusinessRepo.Setup(b => b.ListAllBusiness()).Returns(CreateMockBusiness());
            
            //Act

                this.controller.SearchBusinesses(viewModel);
            //Assert

                Assert.Equal(expected, viewModel.SearchResult.Count);

        }

        [Fact]
        public void ShouldSearchBusinessesByAdressID()
        {
            //AAA
            //Arrange
            SearchBusinessViewModel viewModel = new SearchBusinessViewModel();
            viewModel.Address = 1.ToString();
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

            Business businessList = new Business(1,"TestBusiness1", 1);
            businessLists.Add(businessList);

            businessList = new Business(2,"TestBusiness2", 2);
            businessLists.Add(businessList);

            return businessLists;
        }
    }
}

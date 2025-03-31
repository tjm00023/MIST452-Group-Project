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
    public class CollegeTest
    {
        private Mock<ICollegeRepo> mockCollegeRepo;
        private Mock<IAddressRepo> mockAddressRepo;

        private CollegeController controller;

        public CollegeTest()
        {
            this.mockCollegeRepo = new Mock<ICollegeRepo>();
            this.mockAddressRepo = new Mock<IAddressRepo>();
            this.controller = new CollegeController(this.mockCollegeRepo.Object, this.mockAddressRepo.Object);
        }

        //TDD - Test Driven Development 
        [Fact]
        public void ShouldSearchCollegesByCollegeName()
        {
            //AAA
            //Arrange
            SearchCollegeViewModel viewModel = new SearchCollegeViewModel();
            viewModel.CollegeName = " TestCollege1 ";
            int expected = 1;
            this.mockCollegeRepo.Setup(c => c.ListAllColleges()).Returns(CreateMockCollege());

            //Act

            this.controller.SearchColleges(viewModel);
            //Assert

            Assert.Equal(expected, viewModel.SearchResult.Count);

        }

        [Fact]
        public void ShouldSearchCollegesByAddressName()
        {
            //AAA
            //Arrange
            SearchCollegeViewModel viewModel = new SearchCollegeViewModel();
            viewModel.AddressName = " BeEc ";
            int expected = 1;
            this.mockCollegeRepo.Setup(c => c.ListAllColleges()).Returns(CreateMockCollege());
            //Act
            this.controller.SearchColleges(viewModel);
            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);

        }
        public List<College> CreateMockCollege()
        {
            List<College> collegeLists = new List<College>();
            Address address = new Address("1 Beechurst Ave", "Morgantown", "WV", "26505", "USA");
            College collegeList = new College("TestCollege1", "Blue", "Gold", 1);
            collegeList.Address = address;
            collegeList.CollegeID = 1;
            collegeLists.Add(collegeList);

            address = new Address("Chestnut St", "Pittsburgh", "PA", "15106", "USA");
            collegeList = new College("TestCollege2", "Blue", "Gold", 2);
            collegeList.Address = address;
            collegeList.CollegeID = 2;
            collegeLists.Add(collegeList);

            return collegeLists;
        }
    }
}

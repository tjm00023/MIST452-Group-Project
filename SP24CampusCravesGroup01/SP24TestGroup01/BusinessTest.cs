using Moq;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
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

        [Fact]
        public void ShouldSearchBusinessesByBusinessID()
        {
            //AAA
            //Arrange

            //Act

            //Assert

        }
    }
}

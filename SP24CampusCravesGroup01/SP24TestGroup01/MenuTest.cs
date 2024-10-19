using Moq;
using SP24ClassGroup01;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.Models.Controllers;
using SP24MVCGroup01.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24TestGroup01
{
    public class MenuTest
    {
        private Mock<IMenuRepo> mockMenuRepo;
        private Mock<IBusinessRepo> mockBusinessRepo;
        private MenuController controller;

        public MenuTest()
        {
            this.mockMenuRepo = new Mock<IMenuRepo>();
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.controller = new MenuController(mockMenuRepo.Object, mockBusinessRepo.Object);
        }

        [Fact]
        public void ShouldAddMenu()
        {
            //Arrange
            MenuViewModel viewModel = new MenuViewModel();
            viewModel.MenuName = "Test";
            viewModel.MenuBytes = "";
            viewModel.BusinessID = 1;
            Menu newMenu = null;
            this.mockMenuRepo.Setup(m => m.AddMenu(It.IsAny<Menu>())).Returns(1).Callback<Menu>(m => newMenu = m);

            //Act
            this.controller.AddMenu(viewModel);

            //Assert
            this.mockMenuRepo.Verify(m => m.AddMenu(It.IsAny<Menu>()), Times.Once);
        }
        [Fact]
        public void ShouldNotAddMenuBecauseViewModelInvalid()
        {
            //Arrange
            MenuViewModel viewModel = new MenuViewModel();
            
            viewModel.MenuBytes = "";
            viewModel.BusinessID = 1;
            Menu newMenu = null;
            this.mockMenuRepo.Setup(m => m.AddMenu(It.IsAny<Menu>())).Returns(1).Callback<Menu>(m => newMenu = m);
            string expectedError = "Menu Name is required";

            //Act
            //this.controller.AddMenu(viewModel);
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            //this.mockMenuRepo.Verify(m => m.AddMenu(It.IsAny<Menu>()), Times.Never());
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }
    }
}

using Microsoft.AspNetCore.Http;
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
    public class MenuItemTest
    {
        private Mock<IMenuItemRepo> mockMenuRepo;
        private Mock<IBusinessRepo> mockBusinessRepo;
        private MenuItemController controller;

        public MenuItemTest()
        {
            this.mockMenuRepo = new Mock<IMenuItemRepo>();
            this.mockBusinessRepo = new Mock<IBusinessRepo>();
            this.controller = new MenuItemController(mockMenuRepo.Object, mockBusinessRepo.Object);
        }

        [Fact]
        public void ShouldAddMenu()
        {
            //Arrange
            MenuItemViewModel viewModel = new MenuItemViewModel();
            viewModel.MenuItemName = "Test";
            
            viewModel.BusinessID = 1;

            //This is 100% ChatGPT helping here
            var fileMock = new Mock<IFormFile>();
            var content = "Fake image content";
            var fileName = "test.png";
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(content));
            fileMock.Setup(_ => _.OpenReadStream()).Returns(ms);
            fileMock.Setup(_ => _.FileName).Returns(fileName);
            fileMock.Setup(_ => _.Length).Returns(ms.Length);
            viewModel.MenuItemImage = fileMock.Object;

            MenuItem newMenu = null;
            this.mockMenuRepo.Setup(m => m.AddMenuItem(It.IsAny<MenuItem>())).Returns(1).Callback<MenuItem>(m => newMenu = m);

            //Act
            this.controller.AddMenuItem(viewModel);

            //Assert
            this.mockMenuRepo.Verify(m => m.AddMenuItem(It.IsAny<MenuItem>()), Times.Once);
        }
        [Fact]
        public void ShouldNotAddMenuBecauseViewModelInvalid()
        {
            //Arrange
            MenuItemViewModel viewModel = new MenuItemViewModel();
            viewModel.MenuItemName= "Test";
            
            viewModel.BusinessID = 1;
            MenuItem newMenu = null;
            this.mockMenuRepo.Setup(m => m.AddMenuItem(It.IsAny<MenuItem>())).Returns(1).Callback<MenuItem>(m => newMenu = m);
            string expectedError = "Menu Picture is required";

            //Act
            //this.controller.AddMenu(viewModel);
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            //this.mockMenuRepo.Verify(m => m.AddMenu(It.IsAny<Menu>()), Times.Never());
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }
        [Fact]
        public void ShouldDeleteMenu()
        {
            //Arrange
            int menuID = 1;
            MenuItem menu = new MenuItem(MenuItemType.Alcoholic, "test", "yummy", 1.0, 1);
            this.mockMenuRepo.Setup(m => m.FindMenuItem(menuID)).Returns(menu);

            //Act
            this.controller.DeleteMenuItem(menuID);

            //Assert
            this.mockMenuRepo.Verify(m => m.DeleteMenuItem(menu), Times.Once);
        }
    }
}

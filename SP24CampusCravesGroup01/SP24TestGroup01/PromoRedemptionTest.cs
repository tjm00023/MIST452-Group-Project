using Moq;
using SP24ClassGroup01;
using SP24MVCGroup01.Controllers;
using SP24MVCGroup01.Models;
using SP24MVCGroup01.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SP24TestGroup01
{
    public class PromoRedemptionTest
    {
        private Mock<IPromoRedemptionRepo> mockPromoRedemptionRepo;
        private Mock<IAppUserRepo> mockAppUserRepo;
        private PromoRedemptionController controller;

        public PromoRedemptionTest()
        {
            this.mockPromoRedemptionRepo = new Mock<IPromoRedemptionRepo>();
            this.mockAppUserRepo = new Mock<IAppUserRepo>();
            this.controller = new PromoRedemptionController(mockPromoRedemptionRepo.Object, mockAppUserRepo.Object);
        }

        [Fact]
        public void ShouldClaimAddPromoRedemption()
        {
            //Arrange
            PromoRedemptionViewModel viewModel = new PromoRedemptionViewModel();
            viewModel.GUID = "Test";
            viewModel.PromoID = 1;



            //Act
            this.controller.ClaimPromotion(viewModel);

            //Assert
            this.mockPromoRedemptionRepo.Verify(m => m.ClaimPromotion(It.IsAny<PromoRedemption>()), Times.Once());
        }

        [Fact]
        public void ShouldNotClaimPromoRedemption()
        {
            //Arrange
            PromoRedemptionViewModel viewModel = new PromoRedemptionViewModel();
            //Commented out to test model state
            //viewModel.GUID = "Test";
            viewModel.PromoID = 1;

            string expectedError = "The GUID field is required.";

            //Act
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }
    }
}

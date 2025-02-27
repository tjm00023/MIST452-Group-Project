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
    public class PromotionTest
    {
        private Mock<IPromotionRepo> mockPromotionRepo;

        private PromotionController controller;

        public PromotionTest()
        {
            this.mockPromotionRepo = new Mock<IPromotionRepo>();
            this.controller = new PromotionController(mockPromotionRepo.Object);
        }

        [Fact]
        public void ShouldAddPromotion()
        {
            //Arrange
            PromotionViewModel viewModel = new PromotionViewModel();
            viewModel.PromoTitle = "Test";
            viewModel.PromoDetails = "This is a test promotion details";
            viewModel.BusinessID = 1;

            this.mockPromotionRepo.Setup(b => b.ListAllPromotions()).Returns(CreateMockPromotions());

            //Act
            this.controller.AddPromotion(viewModel);

            //Assert
            this.mockPromotionRepo.Verify(m => m.AddPromotion(It.IsAny<Promotion>()), Times.Once());

        }
        [Fact]
        public void ShouldNotAddEditPromotion()
        {
            //Arrange
            PromotionViewModel viewModel = new PromotionViewModel();

            //Commented out to simulate user leaving blank
            //viewModel.PromoTitle = "Test";

            viewModel.PromoDetails = "This is a test promotion details";
            viewModel.BusinessID = 1;

            this.mockPromotionRepo.Setup(b => b.ListAllPromotions()).Returns(CreateMockPromotions());

            string expectedError = "The PromoTitle field is required.";

            //Act
            List<ValidationResult> result = new List<ValidationResult>();
            bool valid = Validator.TryValidateObject(viewModel, new ValidationContext(viewModel), result);

            //Assert
            Assert.False(valid);
            Assert.Equal(expectedError, result[0].ErrorMessage);
        }

        //Mock Promotion Data
        public List<Promotion> CreateMockPromotions()
        {
            List<Promotion> promotions = new List<Promotion>();

            Promotion promotion = new Promotion("Test Promo 1", "This is test promo 1", 1);
            promotions.Add(promotion);

            promotion = new Promotion("Test Promo 2", "This is test promo 2", 1);
            promotions.Add(promotion);

            promotion = new Promotion("Test Promo 3", "This is test promo 3", 2);
            promotions.Add(promotion);

            return promotions;
        }
    }
}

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
        public void ShouldEditPromotion()
        {
            //Arrange
            PromotionViewModel viewModel = new PromotionViewModel();
            viewModel.PromoID = 1;
            viewModel.PromoTitle = "Test";
            viewModel.PromoDetails = "Test";
            viewModel.PromoValue = 25;
            viewModel.PromoUses = 25;
            viewModel.AvailableDate = new DateTime(2025, 3, 1, 12, 00, 00);
            viewModel.ExpireDate = new DateTime(2025, 4, 1, 12, 00, 00);

            this.mockPromotionRepo.Setup(b => b.ListAllPromotions()).Returns(CreateMockPromotions());

            Promotion oldPromotion = new Promotion("old", "old", 50, 50, new DateTime(2024, 3, 5, 12, 00, 00), new DateTime(2024, 4, 3, 12, 00, 00), 1);
            oldPromotion.PromoID = 1;

            this.mockPromotionRepo.Setup(b => b.FindPromotion(oldPromotion.PromoID)).Returns(oldPromotion);

            //Act
            this.controller.EditPromotion(viewModel);

            //Assert
            this.mockPromotionRepo.Verify(b => b.EditPromotion(It.IsAny<Promotion>()), Times.Once);

            Assert.Equal(viewModel.PromoTitle, oldPromotion.PromoTitle);
            Assert.Equal(viewModel.PromoDetails, oldPromotion.PromoDetails);
            Assert.Equal(viewModel.PromoValue, oldPromotion.PromoAmount);
            Assert.Equal(viewModel.PromoUses, oldPromotion.PromoUses);
            Assert.Equal(viewModel.AvailableDate, oldPromotion.AvailableDateTime);
            Assert.Equal(viewModel.ExpireDate, oldPromotion.ExpirationDateTime);
        }

        [Fact]
        public void ShouldNotAddEditPromotion()
        {
            //Arrange
            PromotionViewModel viewModel = new PromotionViewModel();

            //Commented out to simulate user leaving blank
            //viewModel.PromoTitle = "Test";

            viewModel.PromoDetails = "This is a test promotion details";
            viewModel.PromoValue = 25;
            viewModel.PromoUses = 25;
            viewModel.AvailableDate = new DateTime(2024, 3, 1, 12, 00, 00);
            viewModel.ExpireDate = new DateTime(2024, 4, 1, 12, 00, 00);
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

        [Fact]
        public void ShouldDeleteBusiness()
        {
            //Arrange
            Promotion promotion = new Promotion("Test", "Test Details", 1, 1, DateTime.Now, DateTime.Now.AddDays(5), 1);
            promotion.PromoID = 1;
            this.mockPromotionRepo.Setup(m => m.FindPromotion(promotion.BusinessID)).Returns(promotion);
            //Act
            this.controller.DeletePromotion(promotion.PromoID);


            //Assert
            this.mockPromotionRepo.Verify(m => m.DeletePromotion(promotion), Times.Once);
        }


        //Mock Promotion Data
        public List<Promotion> CreateMockPromotions()
        {
            List<Promotion> promotions = new List<Promotion>();

            Promotion promotion = new Promotion("Test Promo 1", "This is test promo 1", 1, 1, DateTime.Now, DateTime.Now.AddDays(1), 1);
            promotions.Add(promotion);

            promotion = new Promotion("Test Promo 2", "This is test promo 2", 1, 1, DateTime.Now, DateTime.Now.AddDays(1), 1);
            promotions.Add(promotion);

            promotion = new Promotion("Test Promo 3", "This is test promo 3", 1, 1, DateTime.Now, DateTime.Now.AddDays(1), 2);
            promotions.Add(promotion);

            return promotions;
        }
    }
}

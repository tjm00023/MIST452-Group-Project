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
    public class ReviewTest
    {
        private Mock<IReviewRepo> mockReviewRepo;
        private ReviewController controller;
        public ReviewTest()
        {
            this.mockReviewRepo = new Mock<IReviewRepo>();
            this.controller = new ReviewController(this.mockReviewRepo.Object);
        }
        [Fact]
        public void ShouldListAllReviews()
        {
            //AAA Aproach
            //Arange - Setup 

            List<Review> reviews = CreateMockReviews();
            this.mockReviewRepo.Setup(r => r.ListAllReviews()).Returns(reviews);


            //Act - Calling the functionality
            ViewResult result = this.controller.ListAllReviews() as ViewResult;
            List<Review> resultReviews = result.Model as List<Review>;

            //Assert - Compare Expected vs Actual

            Assert.Equal(reviews.Count, resultReviews.Count);

        }
        public List<Review> CreateMockReviews() //Two made up Reviews
        {
            List<Review> reviews = new List<Review>();
            Review review = new Review("This place was great! Had a fun time.", new DateTime(2025, 2, 1), "1625a845-fe9c-4c63-a483-02eb0f4c0e2d");
            review.ReviewRating = ReviewRating.Five;
            reviews.Add(review);
            review = new Review("This place was okay! Had a decent time.", new DateTime(2025, 1, 20), "a10cf134-5cc1-4184-a82f-135b1765f7df");
            review.ReviewRating = ReviewRating.Three;
            reviews.Add(review);

            return reviews;
        }

        [Fact]
        public void ShouldSearchReviewByRating()
        {
            //AAA
            //Arange
            SearchReviewViewModel viewModel = new SearchReviewViewModel();
            viewModel.ReviewRating = ReviewRating.Five;
            int expected = 1;
            this.mockReviewRepo.Setup(r => r.ListAllReviews()).Returns(CreateMockReviews());
            //Act
            this.controller.SearchReviews(viewModel);
            //Assert
            Assert.Equal(expected, viewModel.SearchResult.Count);
        }

        [Fact]
        public void ShouldSearchReviewByEventID()
        {
            //AAA
            //Arange
            SearchReviewViewModel viewModel = new SearchReviewViewModel();
            viewModel.EventID = 1;
            int expected = 1;
            this.mockReviewRepo.Setup(r => r.ListAllReviews()).Returns(CreateMockReviews());
            //Act
            this.controller.SearchReviews(viewModel);
            //Assert
            Assert.Equal(expected, viewModel.EventID);
        }
        [Fact]
        public void ShouldSearchReviewByBusinessID()
        {
            //AAA
            //Arange
            SearchReviewViewModel viewModel = new SearchReviewViewModel();
            viewModel.BusinessID = 1;
            int expected = 1;
            this.mockReviewRepo.Setup(r => r.ListAllReviews()).Returns(CreateMockReviews());
            //Act
            this.controller.SearchReviews(viewModel);
            //Assert
            Assert.Equal(expected, viewModel.BusinessID);
        }
    }
}

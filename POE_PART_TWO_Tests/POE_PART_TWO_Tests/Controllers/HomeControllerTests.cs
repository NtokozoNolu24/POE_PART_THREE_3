using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Moq;
using POE_PART_TWO.Controllers;
using POE_PART_TWO.Data;
using POE_PART_TWO.Models;
using POE_PART_TWO_Tests;
using Xunit;

namespace POE_PART_TWO.Tests.Controllers
{
    public class HomeControllerTests
    {
        private readonly Mock<AppDbContext> _mockContext;
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _mockContext = new Mock<AppDbContext>();
            _controller = new HomeController(_mockContext.Object);
        }

        [Fact]
        public void Dashboard_ReturnsViewResult()
        {
            var result = _controller.Dashboard();
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Dashboard", viewResult?.ViewName ?? "Dashboard");
        }

        [Fact]
        public void Claims_ReturnsViewWithClaimsList()
        {
            var mockClaims = new List<LecturerClaim>
            {
                new LecturerClaim { ClaimID = 1, Username = "test1", ClaimStatus = "Pending" },
                new LecturerClaim { ClaimID = 2, Username = "test2", ClaimStatus = "Approved" }
            }.AsQueryable();

            var mockSet = TestHelpers.CreateMockDbSet(mockClaims);
            _mockContext.Setup(c => c.LecturerClaims).Returns(mockSet.Object);

            var controller = new HomeController(_mockContext.Object);
            var result = controller.Claims() as ViewResult;

            Assert.NotNull(result);
            var model = Assert.IsAssignableFrom<IEnumerable<LecturerClaim>>(result.Model);
            Assert.Equal(2, model.Count());
        }

        [Fact]
        public void Login_Get_ReturnsView()
        {
            var result = _controller.Login();
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Login_Post_ValidUser_RedirectsToDashboard()
        {
            var user = new User { Username = "john", Password = "123" };
            _mockContext.Setup(x => x.Users).Returns(TestHelpers.CreateMockDbSet(new[]
            {
                new User { Username = "john", Password = "123" }
            }).Object);

            var controller = new HomeController(_mockContext.Object);
            var result = controller.Login(user) as RedirectToActionResult;

            Assert.NotNull(result);
            Assert.Equal("Dashboard", result.ActionName);
        }

        [Fact]
        public void Login_Post_InvalidUser_ReturnsView()
        {
            var user = new User { Username = "wrong", Password = "wrong" };
            _mockContext.Setup(x => x.Users).Returns(TestHelpers.CreateMockDbSet(new[]
            {
                new User { Username = "john", Password = "123" }
            }).Object);

            var controller = new HomeController(_mockContext.Object);
            var result = controller.Login(user);

            Assert.IsType<ViewResult>(result);
        }
    }
}

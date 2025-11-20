using Xunit;
using Microsoft.AspNetCore.Mvc;
using POE_PART_TWO.Controllers;
using POE_PART_TWO.Models;

namespace POE_PART_TWO_Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Dashboard_ReturnsViewResult()
        {
            // Arrange
            var controller = new HomeController();

            // Act
            var result = controller.Dashboard() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ViewResult>(result);
        }
    }
}
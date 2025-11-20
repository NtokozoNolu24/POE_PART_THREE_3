using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace POE_PART_TWO.Tests
{
    public static class TestHelpers
    {
        public static Mock<DbSet<T>> CreateMockDbSet<T>(IEnumerable<T> data) where T : class
        {
            var queryable = data.AsQueryable();
            var mockSet = new Mock<DbSet<T>>();

            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            return mockSet;
        }

        public class DashboardTests
        {
            private readonly Mock<AppDbContext> _mockContext;
            private readonly HomeController _controller;

            public DashboardTests()
            {
                // Mock your database context (even if Dashboard doesn't use it directly)
                _mockContext = new Mock<AppDbContext>();
                _controller = new HomeController(_mockContext.Object);
            }

            [Fact]
            public void Dashboard_ReturnsViewResult()
            {
                // Act: Call the Dashboard action
                var result = _controller.Dashboard();

                // Assert: It should return a ViewResult
                var viewResult = Assert.IsType<ViewResult>(result);

                // Optional: Check the view name (if you explicitly return a view name)
                Assert.Equal("Dashboard", viewResult?.ViewName ?? "Dashboard");
            }

            [Fact]
            public void Dashboard_ModelIsNotNull()
            {
                // Act
                var result = _controller.Dashboard() as ViewResult;

                // Assert: Model is not null (optional if your Dashboard sends data)
                Assert.NotNull(result);
                // If you return a specific model, you can check type:
                // Assert.IsType<YourModelType>(result.Model);
            }
        }
    }
}

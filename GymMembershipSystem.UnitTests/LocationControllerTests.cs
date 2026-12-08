using GymMembershipSystemTest.Controllers;
using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class LocationControllerTests
{
    private Mock<ILocationService> _mockService = null!;
    private LocationController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<ILocationService>();
        _controller = new LocationController(_mockService.Object);
    }

    [TestMethod]
    public async Task Index_ReturnsViewResult_WithListOfLocations()
    {
        // Arrange
        var items = new List<Location>
        {
            new Location { Id = 1, Room = "Room 1" },
            new Location { Id = 2, Room = "Room 2" }
        };
        _mockService.Setup(s => s.GetAllLocationsAsync()).ReturnsAsync(items);

        // Act
        var result = await _controller.Index();
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as List<Location>;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Count);
        Assert.IsInstanceOfType(model, typeof(List<Location>));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    [DataRow(1, "Room 1")]
    [DataRow(2, "Room 2")]
    public async Task Details_ReturnsViewResult_WithLocation(int id, string expectedValue)
    {
        // Arrange
        var item = new Location { Id = id, Room = expectedValue };
        _mockService.Setup(s => s.GetLocationByIdAsync(id)).ReturnsAsync(item);

        // Act
        var result = await _controller.Details(id);
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as Location;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(expectedValue, model.Room);
        Assert.IsInstanceOfType(model, typeof(Location));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    public async Task Details_InvalidId_ReturnsNotFound()
    {
        // Arrange
        int id = 99;
        _mockService.Setup(s => s.GetLocationByIdAsync(id)).ReturnsAsync((Location?)null);

        // Act
        var result = await _controller.Details(id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
}

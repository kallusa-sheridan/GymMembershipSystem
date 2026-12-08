using GymMembershipSystemTest.Controllers;
using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class PersonalTrainerControllerTests
{
    private Mock<IPersonalTrainerService> _mockService = null!;
    private PersonalTrainerController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IPersonalTrainerService>();
        _controller = new PersonalTrainerController(_mockService.Object);
    }

    [TestMethod]
    public async Task Index_ReturnsViewResult_WithListOfPersonalTrainers()
    {
        // Arrange
        var items = new List<PersonalTrainer>
        {
            new PersonalTrainer { Id = 1, Name = "Jordan" },
            new PersonalTrainer { Id = 2, Name = "Taylor" }
        };
        _mockService.Setup(s => s.GetAllTrainersAsync()).ReturnsAsync(items);

        // Act
        var result = await _controller.Index();
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as List<PersonalTrainer>;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Count);
        Assert.IsInstanceOfType(model, typeof(List<PersonalTrainer>));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    [DataRow(1, "Jordan")]
    [DataRow(2, "Taylor")]
    public async Task Details_ReturnsViewResult_WithPersonalTrainer(int id, string expectedValue)
    {
        // Arrange
        var item = new PersonalTrainer { Id = id, Name = expectedValue };
        _mockService.Setup(s => s.GetTrainerDetailsAsync(id)).ReturnsAsync(item);

        // Act
        var result = await _controller.Details(id);
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as PersonalTrainer;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(expectedValue, model.Name);
        Assert.IsInstanceOfType(model, typeof(PersonalTrainer));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    public async Task Details_InvalidId_ReturnsNotFound()
    {
        // Arrange
        int id = 99;
        _mockService.Setup(s => s.GetTrainerDetailsAsync(id)).ReturnsAsync((PersonalTrainer?)null);

        // Act
        var result = await _controller.Details(id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
}

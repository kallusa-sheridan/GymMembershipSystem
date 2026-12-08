using GymMembershipSystemTest.Controllers;
using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class AppointmentControllerTests
{
    private Mock<IAppointmentService> _mockService = null!;
    private AppointmentController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IAppointmentService>();
        _controller = new AppointmentController(_mockService.Object, new Mock<IMemberService>().Object,
            new Mock<IPersonalTrainerService>().Object, new Mock<ILocationService>().Object);
    }

    [TestMethod]
    public async Task Index_ReturnsViewResult_WithListOfAppointments()
    {
        // Arrange
        var items = new List<Appointment>
        {
            new Appointment { Id = 1, MemberId = 1 },
            new Appointment { Id = 2, MemberId = 2 }
        };
        _mockService.Setup(s => s.GetAllAppointmentsAsync(AppointmentStatus.Scheduled)).ReturnsAsync(items);

        // Act
        var result = await _controller.Index(AppointmentStatus.Scheduled);
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as List<Appointment>;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Count);
        Assert.IsInstanceOfType(model, typeof(List<Appointment>));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    [DataRow(1, 1)]
    [DataRow(2, 2)]
    public async Task Details_ReturnsViewResult_WithAppointment(int id, int expectedValue)
    {
        // Arrange
        var item = new Appointment { Id = id, MemberId = expectedValue };
        _mockService.Setup(s => s.GetAppointmentByIdAsync(id)).ReturnsAsync(item);

        // Act
        var result = await _controller.Details(id);
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as Appointment;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(expectedValue, model.MemberId);
        Assert.IsInstanceOfType(model, typeof(Appointment));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    public async Task Details_InvalidId_ReturnsNotFound()
    {
        // Arrange
        int id = 99;
        _mockService.Setup(s => s.GetAppointmentByIdAsync(id)).ReturnsAsync((Appointment?)null);

        // Act
        var result = await _controller.Details(id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
}

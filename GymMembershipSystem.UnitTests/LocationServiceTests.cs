using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;
using GymMembershipSystemTest.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class LocationServiceTests
{
    private Mock<ILocationRepository> _mockRepo = null!;
    private LocationService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new Mock<ILocationRepository>();
        _service = new LocationService(_mockRepo.Object);
    }

    [TestMethod]
    public async Task AddLocation_ValidInput_ReturnsSavedLocation()
    {
        // Arrange
        var item = new Location { BranchName = "Toronto", Room = "Studio" };
        _mockRepo.Setup(r => r.RoomExistsAsync("Toronto", "Studio", 0)).ReturnsAsync(false);
        _mockRepo.Setup(r => r.AddLocationAsync(item)).ReturnsAsync(item);

        // Act
        var result = await _service.AddLocationAsync(item);

        // Assert
        Assert.AreEqual(item, result);
    }

    [TestMethod]
    public async Task UpdateLocation_ValidInput_UpdatesExistingLocation()
    {
        // Arrange
        var existing = new Location { Id = 1, BranchName = "Toronto", Room = "Studio" };
        var edited = new Location { Id = 1, BranchName = "Mississauga", Room = "Room 2" };
        _mockRepo.Setup(r => r.GetLocationByIdAsync(1)).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.RoomExistsAsync("Mississauga", "Room 2", 1)).ReturnsAsync(false);
        _mockRepo.Setup(r => r.UpdateLocationAsync(existing)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateLocationAsync(1, edited);

        // Assert
        Assert.AreEqual(existing, result);
        Assert.AreEqual(edited.BranchName, existing.BranchName);
        Assert.AreEqual(edited.Room, existing.Room);
    }

    [TestMethod]
    public async Task AddLocation_DuplicateRoom_ThrowsException()
    {
        // Arrange
        var room = new Location { BranchName = "Toronto", Room = "Studio" };
        _mockRepo.Setup(r => r.RoomExistsAsync("Toronto", "Studio", 0)).ReturnsAsync(true);

        // Act
        string? errorMessage = null;
        try
        {
            await _service.AddLocationAsync(room);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("already has a room"));
    }

    [TestMethod]
    public async Task DeleteLocation_HasAppointmentHistory_ThrowsException()
    {
        // Arrange
        _mockRepo.Setup(r => r.HasAppointmentsAsync(1)).ReturnsAsync(true);

        // Act
        string? errorMessage = null;
        try
        {
            await _service.DeleteLocationAsync(1);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("appointment history"));
    }
}

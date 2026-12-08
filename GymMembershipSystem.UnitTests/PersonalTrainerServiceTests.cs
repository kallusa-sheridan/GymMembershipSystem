using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;
using GymMembershipSystemTest.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class PersonalTrainerServiceTests
{
    private Mock<IPersonalTrainerRepository> _mockRepo = null!;
    private PersonalTrainerService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new Mock<IPersonalTrainerRepository>();
        _service = new PersonalTrainerService(_mockRepo.Object);
    }

    [TestMethod]
    public async Task AddTrainer_ValidInput_ReturnsSavedTrainer()
    {
        // Arrange
        var item = new PersonalTrainer { Name = "Alex", SessionFee = 50m };
        _mockRepo.Setup(r => r.AddTrainerAsync(item)).ReturnsAsync(item);

        // Act
        var result = await _service.AddTrainerAsync(item);

        // Assert
        Assert.AreEqual(item, result);
    }

    [TestMethod]
    public async Task UpdateTrainer_ValidInput_UpdatesExistingTrainer()
    {
        // Arrange
        var existing = new PersonalTrainer { Id = 1, Name = "Alex", SessionFee = 50m };
        var edited = new PersonalTrainer { Id = 1, Name = "Sam", SessionFee = 75m };
        _mockRepo.Setup(r => r.GetTrainerByIdAsync(1)).ReturnsAsync(existing);
        _mockRepo.Setup(r => r.UpdateTrainerAsync(existing)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateTrainerAsync(1, edited);

        // Assert
        Assert.AreEqual(existing, result);
        Assert.AreEqual(edited.Name, existing.Name);
        Assert.AreEqual(edited.SessionFee, existing.SessionFee);
    }

    [TestMethod]
    public async Task DeleteTrainer_HasAppointmentHistory_ThrowsException()
    {
        // Arrange
        _mockRepo.Setup(r => r.HasAppointmentsAsync(1)).ReturnsAsync(true);

        // Act
        string? errorMessage = null;
        try
        {
            await _service.DeleteTrainerAsync(1);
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

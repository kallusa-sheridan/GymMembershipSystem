using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;
using GymMembershipSystemTest.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class AppointmentServiceTests
{
    private Mock<IAppointmentRepository> _mockAppointmentRepo = null!;
    private Mock<IMemberRepository> _mockMemberRepo = null!;
    private Mock<IPersonalTrainerRepository> _mockTrainerRepo = null!;
    private Mock<ILocationRepository> _mockLocationRepo = null!;
    private AppointmentService _service = null!;
    private Appointment _booking = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAppointmentRepo = new Mock<IAppointmentRepository>();
        _mockMemberRepo = new Mock<IMemberRepository>();
        _mockTrainerRepo = new Mock<IPersonalTrainerRepository>();
        _mockLocationRepo = new Mock<ILocationRepository>();
        _service = new AppointmentService(_mockAppointmentRepo.Object, _mockMemberRepo.Object,
            _mockTrainerRepo.Object, _mockLocationRepo.Object);

        // Set up a valid booking for each test.
        _booking = new Appointment
        {
            MemberId = 1, PersonalTrainerId = 2, LocationId = 3,
            AppointmentDate = DateTime.Now.AddDays(2)
        };
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1))
            .ReturnsAsync(new Member { Id = 1, Status = MemberStatus.Active });
        _mockTrainerRepo.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);
        _mockLocationRepo.Setup(r => r.ExistsAsync(3)).ReturnsAsync(true);
        _mockAppointmentRepo.Setup(r => r.GetActiveAppointmentsBetweenAsync(
            _booking.AppointmentDate.AddHours(-1), _booking.AppointmentDate.AddHours(1)))
            .ReturnsAsync(new List<Appointment>());
    }

    [TestMethod]
    public async Task BookAppointment_ValidBooking_SavesScheduledAppointment()
    {
        // Arrange
        var appointment = _booking;
        appointment.Status = AppointmentStatus.Completed;
        _mockAppointmentRepo.Setup(r => r.AddAppointmentAsync(appointment)).ReturnsAsync(appointment);

        // Act
        var result = await _service.BookAppointmentAsync(appointment);

        // Assert
        Assert.AreEqual(AppointmentStatus.Scheduled, result.Status);
        Assert.AreEqual(appointment, result);
    }

    [TestMethod]
    [DataRow(MemberStatus.Frozen)]
    [DataRow(MemberStatus.Cancelled)]
    public async Task BookAppointment_InactiveMember_ThrowsException(MemberStatus status)
    {
        // Arrange
        var appointment = _booking;
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1)).ReturnsAsync(new Member { Id = 1, Status = status });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.BookAppointmentAsync(appointment);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("Only active members"));
    }

    [TestMethod]
    public async Task BookAppointment_OverlappingTrainer_ThrowsException()
    {
        // Arrange
        var appointment = _booking;
        var overlapping = new Appointment { Id = 8, MemberId = 11, PersonalTrainerId = 2, LocationId = 33, AppointmentDate = appointment.AppointmentDate.AddMinutes(30) };
        _mockAppointmentRepo.Setup(r => r.GetActiveAppointmentsBetweenAsync(appointment.AppointmentDate.AddHours(-1), appointment.AppointmentDate.AddHours(1)))
            .ReturnsAsync(new List<Appointment> { overlapping });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.BookAppointmentAsync(appointment);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("trainer already has a session"));
    }

    [TestMethod]
    public async Task BookAppointment_OverlappingRoom_ThrowsException()
    {
        // Arrange
        var appointment = _booking;
        var overlapping = new Appointment { Id = 8, MemberId = 11, PersonalTrainerId = 22, LocationId = 3, AppointmentDate = appointment.AppointmentDate.AddMinutes(30) };
        _mockAppointmentRepo.Setup(r => r.GetActiveAppointmentsBetweenAsync(appointment.AppointmentDate.AddHours(-1), appointment.AppointmentDate.AddHours(1)))
            .ReturnsAsync(new List<Appointment> { overlapping });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.BookAppointmentAsync(appointment);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("room is already booked"));
    }

    [TestMethod]
    public async Task BookAppointment_OverlappingMember_ThrowsException()
    {
        // Arrange
        var appointment = _booking;
        var overlapping = new Appointment { Id = 8, MemberId = 1, PersonalTrainerId = 22, LocationId = 33, AppointmentDate = appointment.AppointmentDate.AddMinutes(30) };
        _mockAppointmentRepo.Setup(r => r.GetActiveAppointmentsBetweenAsync(appointment.AppointmentDate.AddHours(-1), appointment.AppointmentDate.AddHours(1)))
            .ReturnsAsync(new List<Appointment> { overlapping });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.BookAppointmentAsync(appointment);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("member already has an appointment"));
    }

    [TestMethod]
    public async Task BookAppointment_PastDate_ThrowsException()
    {
        // Arrange
        var appointment = _booking;
        appointment.AppointmentDate = DateTime.Now.AddDays(-1);

        // Act
        string? errorMessage = null;
        try
        {
            await _service.BookAppointmentAsync(appointment);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("future date and time"));
    }

    [TestMethod]
    public async Task RescheduleAppointment_ValidBooking_IgnoresOwnIdAndUpdatesDate()
    {
        // Arrange
        var edited = _booking;
        edited.Id = 5;
        edited.Status = AppointmentStatus.Cancelled;
        var existing = new Appointment { Id = 5, MemberId = 1, PersonalTrainerId = 2, LocationId = 3, AppointmentDate = edited.AppointmentDate.AddMinutes(-30) };
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(existing);
        _mockAppointmentRepo.Setup(r => r.GetActiveAppointmentsBetweenAsync(edited.AppointmentDate.AddHours(-1), edited.AppointmentDate.AddHours(1)))
            .ReturnsAsync(new List<Appointment> { existing });
        _mockAppointmentRepo.Setup(r => r.UpdateAppointmentAsync(existing)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.RescheduleAppointmentAsync(5, edited);

        // Assert
        Assert.AreEqual(existing, result);
        Assert.AreEqual(edited.AppointmentDate, existing.AppointmentDate);
        Assert.AreEqual(AppointmentStatus.Scheduled, existing.Status);
    }

    [TestMethod]
    public async Task CompleteAppointment_Scheduled_ChangesStatus()
    {
        // Arrange
        var appointment = new Appointment { Id = 5, AppointmentDate = DateTime.Now.AddHours(-2) };
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(appointment);
        _mockAppointmentRepo.Setup(r => r.UpdateAppointmentAsync(appointment)).Returns(Task.CompletedTask);

        // Act
        await _service.CompleteAppointmentAsync(5);

        // Assert
        Assert.AreEqual(AppointmentStatus.Completed, appointment.Status);
    }

    [TestMethod]
    public async Task MarkNoShow_Scheduled_ChangesStatus()
    {
        // Arrange
        var appointment = new Appointment { Id = 5, AppointmentDate = DateTime.Now.AddHours(-2) };
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(appointment);
        _mockAppointmentRepo.Setup(r => r.UpdateAppointmentAsync(appointment)).Returns(Task.CompletedTask);

        // Act
        await _service.MarkNoShowAsync(5);

        // Assert
        Assert.AreEqual(AppointmentStatus.NoShow, appointment.Status);
    }

    [TestMethod]
    public async Task CancelAppointment_Scheduled_ChangesStatus()
    {
        // Arrange
        var appointment = new Appointment { Id = 5, AppointmentDate = DateTime.Now.AddDays(1) };
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(appointment);
        _mockAppointmentRepo.Setup(r => r.UpdateAppointmentAsync(appointment)).Returns(Task.CompletedTask);

        // Act
        await _service.CancelAppointmentAsync(5);

        // Assert
        Assert.AreEqual(AppointmentStatus.Cancelled, appointment.Status);
    }

    [TestMethod]
    public async Task CompleteAppointment_FutureBooking_ThrowsException()
    {
        // Arrange
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(new Appointment { Id = 5, AppointmentDate = DateTime.Now.AddDays(1) });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.CompleteAppointmentAsync(5);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("before it has started"));
    }

    [TestMethod]
    [DataRow(AppointmentStatus.Completed)]
    [DataRow(AppointmentStatus.NoShow)]
    [DataRow(AppointmentStatus.Cancelled)]
    public async Task DeleteAppointment_FinalStatus_ThrowsException(AppointmentStatus status)
    {
        // Arrange
        _mockAppointmentRepo.Setup(r => r.GetAppointmentByIdAsync(5)).ReturnsAsync(new Appointment { Id = 5, Status = status });

        // Act
        string? errorMessage = null;
        try
        {
            await _service.DeleteAppointmentAsync(5);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("Only scheduled appointments"));
    }
}

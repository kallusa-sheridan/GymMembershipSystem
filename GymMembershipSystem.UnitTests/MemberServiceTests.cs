using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Repositories;
using GymMembershipSystemTest.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class MemberServiceTests
{
    private Mock<IMemberRepository> _mockMemberRepo = null!;
    private Mock<IAppointmentRepository> _mockAppointmentRepo = null!;
    private MemberService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockMemberRepo = new Mock<IMemberRepository>();
        _mockAppointmentRepo = new Mock<IAppointmentRepository>();
        _service = new MemberService(_mockMemberRepo.Object, _mockAppointmentRepo.Object);
    }

    [TestMethod]
    [DataRow(MembershipType.Student, 1999)]
    [DataRow(MembershipType.Basic, 2999)]
    [DataRow(MembershipType.Standard, 4999)]
    [DataRow(MembershipType.Premium, 7999)]
    public async Task AddMember_ValidType_SetsCorrectFeeAndActiveStatus(MembershipType type, int expectedFeeInCents)
    {
        // Arrange
        var member = new Member { Name = "Alex", MembershipType = type, Fee = 0, Status = MemberStatus.Frozen };
        _mockMemberRepo.Setup(r => r.AddMemberAsync(member)).ReturnsAsync(member);

        // Act
        var result = await _service.AddMemberAsync(member);

        // Assert
        Assert.AreEqual(expectedFeeInCents / 100m, result.Fee);
        Assert.AreEqual(MemberStatus.Active, result.Status);
    }

    [TestMethod]
    public async Task AddMember_FutureJoinDate_ThrowsException()
    {
        // Arrange
        var member = new Member { Name = "Alex", JoinDate = DateTime.Today.AddDays(1) };

        // Act
        string? errorMessage = null;
        try
        {
            await _service.AddMemberAsync(member);
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
        }

        // Assert
        Assert.IsNotNull(errorMessage);
        Assert.IsTrue(errorMessage.Contains("Join date cannot be in the future"));
    }

    [TestMethod]
    public async Task GetActiveMembers_ReturnsOnlyActiveMembers()
    {
        // Arrange
        var active = new Member { Id = 1, Status = MemberStatus.Active };
        var frozen = new Member { Id = 2, Status = MemberStatus.Frozen };
        var cancelled = new Member { Id = 3, Status = MemberStatus.Cancelled };
        _mockMemberRepo.Setup(r => r.GetAllMembersAsync()).ReturnsAsync(new List<Member> { active, frozen, cancelled });

        // Act
        var result = (await _service.GetActiveMembersAsync()).ToList();

        // Assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(active.Id, result[0].Id);
    }

    [TestMethod]
    public async Task UpdateMember_ValidChanges_RecalculatesFeeAndPreservesStatus()
    {
        // Arrange
        var existing = new Member { Id = 1, Name = "Old", MembershipType = MembershipType.Basic, Status = MemberStatus.Frozen };
        var edited = new Member { Id = 1, Name = "New", MembershipType = MembershipType.Premium, JoinDate = DateTime.Today.AddDays(-10), Status = MemberStatus.Active };
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1)).ReturnsAsync(existing);
        _mockMemberRepo.Setup(r => r.UpdateMemberAsync(existing)).Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateMemberAsync(1, edited);

        // Assert
        Assert.AreEqual(existing, result);
        Assert.AreEqual("New", existing.Name);
        Assert.AreEqual(MembershipType.Premium, existing.MembershipType);
        Assert.AreEqual(79.99m, existing.Fee);
        Assert.AreEqual(edited.JoinDate, existing.JoinDate);
        Assert.AreEqual(MemberStatus.Frozen, existing.Status);
    }

    [TestMethod]
    public async Task FreezeMembership_ValidMember_ChangesStatusAndCancelsAppointments()
    {
        // Arrange
        var member = new Member { Id = 1, Status = MemberStatus.Active };
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1)).ReturnsAsync(member);
        _mockMemberRepo.Setup(r => r.UpdateMemberAsync(member)).Returns(Task.CompletedTask);
        _mockAppointmentRepo.Setup(r => r.CancelScheduledAppointmentsForMemberAsync(1, It.IsAny<DateTime>())).ReturnsAsync(2);

        // Act
        var result = await _service.FreezeMembershipAsync(1);

        // Assert
        Assert.AreEqual(MemberStatus.Frozen, member.Status);
        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public async Task ReactivateMembership_FrozenMember_BecomesActive()
    {
        // Arrange
        var member = new Member { Id = 1, Status = MemberStatus.Frozen };
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1)).ReturnsAsync(member);
        _mockMemberRepo.Setup(r => r.UpdateMemberAsync(member)).Returns(Task.CompletedTask);

        // Act
        await _service.ReactivateMembershipAsync(1);

        // Assert
        Assert.AreEqual(MemberStatus.Active, member.Status);
    }

    [TestMethod]
    [DataRow(MemberStatus.Active)]
    [DataRow(MemberStatus.Frozen)]
    public async Task CancelMembership_ValidMember_ChangesStatusAndCancelsAppointments(MemberStatus status)
    {
        // Arrange
        var member = new Member { Id = 1, Status = status };
        _mockMemberRepo.Setup(r => r.GetMemberByIdAsync(1)).ReturnsAsync(member);
        _mockMemberRepo.Setup(r => r.UpdateMemberAsync(member)).Returns(Task.CompletedTask);
        _mockAppointmentRepo.Setup(r => r.CancelScheduledAppointmentsForMemberAsync(1, It.IsAny<DateTime>())).ReturnsAsync(2);

        // Act
        var result = await _service.CancelMembershipAsync(1);

        // Assert
        Assert.AreEqual(MemberStatus.Cancelled, member.Status);
        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public async Task DeleteMember_HasAppointmentHistory_ThrowsException()
    {
        // Arrange
        _mockMemberRepo.Setup(r => r.HasAppointmentsAsync(1)).ReturnsAsync(true);

        // Act
        string? errorMessage = null;
        try
        {
            await _service.DeleteMemberAsync(1);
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

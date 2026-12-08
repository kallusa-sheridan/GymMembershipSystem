using GymMembershipSystemTest.Controllers;
using GymMembershipSystemTest.Models;
using GymMembershipSystemTest.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace GymMembershipSystem.UnitTests;

[TestClass]
public class MemberControllerTests
{
    private Mock<IMemberService> _mockService = null!;
    private MemberController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IMemberService>();
        _controller = new MemberController(_mockService.Object);
    }

    [TestMethod]
    public async Task Index_ReturnsViewResult_WithListOfMembers()
    {
        // Arrange
        var items = new List<Member>
        {
            new Member { Id = 1, Name = "Alex" },
            new Member { Id = 2, Name = "Sam" }
        };
        _mockService.Setup(s => s.GetAllMembersAsync()).ReturnsAsync(items);

        // Act
        var result = await _controller.Index();
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as List<Member>;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Count);
        Assert.IsInstanceOfType(model, typeof(List<Member>));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    [DataRow(1, "Alex")]
    [DataRow(2, "Sam")]
    public async Task Details_ReturnsViewResult_WithMember(int id, string expectedValue)
    {
        // Arrange
        var item = new Member { Id = id, Name = expectedValue };
        _mockService.Setup(s => s.GetMemberDetailsAsync(id)).ReturnsAsync(item);

        // Act
        var result = await _controller.Details(id);
        var viewResult = result as ViewResult;
        var model = viewResult?.Model as Member;

        // Assert
        Assert.IsNotNull(viewResult);
        Assert.IsNotNull(model);
        Assert.AreEqual(expectedValue, model.Name);
        Assert.IsInstanceOfType(model, typeof(Member));
        Assert.IsInstanceOfType(viewResult, typeof(ViewResult));
    }

    [TestMethod]
    public async Task Details_InvalidId_ReturnsNotFound()
    {
        // Arrange
        int id = 99;
        _mockService.Setup(s => s.GetMemberDetailsAsync(id)).ReturnsAsync((Member?)null);

        // Act
        var result = await _controller.Details(id);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }
}

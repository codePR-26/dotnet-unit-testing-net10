using Xunit;
using Moq;
using MyApp.Services;
using MyApp.Repositories;

public class UserServiceTests
{
    [Fact]
    public void HasUsers_ReturnsTrue_WhenCountGreaterThanZero()
    {
        // Arrange
        var mockRepo = new Mock<IUserRepo>();
        mockRepo.Setup(r => r.GetUserCount()).Returns(5);

        var service = new UserService(mockRepo.Object);

        // Act
        var result = service.HasUsers();

        // Assert
        Assert.True(result);
    }
}
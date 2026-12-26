using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenExists_ReturnsClub()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default))
                .ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(club.Id, result.Id);
        Assert.Equal("Tech Club", result.Name);
    }

    [Fact]
    public async Task GetClubById_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(missingId, default))
                .ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(missingId));

        // Assert
        Assert.Null(result);
    }
}

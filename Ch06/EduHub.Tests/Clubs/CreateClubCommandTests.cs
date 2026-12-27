using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        // Arrange
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);

        // Act
        var club = await handler.HandleAsync(new CreateClubCommand("  IT Club  ", "Tech club"));

        // Assert
        Assert.Equal("IT Club", club.Name);
        Assert.Equal("Tech club", club.Description);
        repo.Verify(r => r.AddAsync(club, default), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string name)
    {
        // Arrange
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() =>
            handler.HandleAsync(new CreateClubCommand(name, "Desc")));
        repo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
}

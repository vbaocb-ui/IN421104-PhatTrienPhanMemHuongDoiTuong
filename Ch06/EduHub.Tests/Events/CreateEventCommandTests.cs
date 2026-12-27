using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        // Arrange
        var events = new Mock<IEventRepository>();
        var clubs = new Mock<IClubRepository>();
        var club = Club.Create("Tech Club", "Desc");
        var startTime = DateTime.UtcNow.AddDays(7);
        clubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);

        // Act
        var ev = await handler.HandleAsync(new CreateEventCommand(club.Id, "Workshop", 50, startTime));

        // Assert
        Assert.Equal("Workshop", ev.Name);
        Assert.Equal(club.Id, ev.ClubId);
        Assert.Equal(50, ev.Capacity);
        Assert.Equal(startTime, ev.StartTime);
        events.Verify(e => e.AddAsync(ev, default), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException(int capacity)
    {
        // Arrange
        var events = new Mock<IEventRepository>();
        var clubs = new Mock<IClubRepository>();
        var club = Club.Create("Tech Club", "Desc");
        clubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.HandleAsync(new CreateEventCommand(club.Id, "Workshop", capacity, DateTime.UtcNow.AddDays(7))));
        events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var events = new Mock<IEventRepository>();
        var clubs = new Mock<IClubRepository>();
        var clubId = Guid.NewGuid();
        clubs.Setup(c => c.GetByIdAsync(clubId, default)).ReturnsAsync((Club?)null);
        var handler = new CreateEventCommandHandler(events.Object, clubs.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.HandleAsync(new CreateEventCommand(clubId, "Workshop", 10, DateTime.UtcNow.AddDays(7))));
        events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
}

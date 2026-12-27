using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _regs = new();
    private readonly Event _event =
        Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(7), capacity: 2);

    public RegisterForEventTests()
        => _events.Setup(e => e.GetByIdAsync(_event.Id, default)).ReturnsAsync(_event);

    private RegisterForEventCommandHandler Handler() => new(_events.Object, _regs.Object);

    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(1);

        // Act
        var reg = await Handler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId));

        // Assert
        Assert.Equal(_event.Id, reg.EventId);
        Assert.Equal(memberId, reg.MemberId);
        Assert.Equal("Confirmed", reg.Status);
        _regs.Verify(r => r.AddAsync(reg, default), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(2);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Handler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId)));
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Handler().HandleAsync(new RegisterForEventCommand(_event.Id, memberId)));
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Never);
    }
}

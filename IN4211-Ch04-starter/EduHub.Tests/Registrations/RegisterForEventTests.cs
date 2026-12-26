using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private static Event CreateSampleEvent(int capacity = 10)
        => Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity);

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var ev = CreateSampleEvent(capacity: 10);
        var memberId = Guid.NewGuid();

        var events = new Mock<IEventRepository>();
        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);

        var registrations = new Mock<IRegistrationRepository>();
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        var result = await handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal(memberId, result.MemberId);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        var events = new Mock<IEventRepository>();
        events.Setup(e => e.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new RegisterForEventCommand(Guid.NewGuid(), Guid.NewGuid())));

        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var ev = CreateSampleEvent(capacity: 10);
        var memberId = Guid.NewGuid();

        var events = new Mock<IEventRepository>();
        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);

        var registrations = new Mock<IRegistrationRepository>();
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var uow = new Mock<IUnitOfWork>();

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        var ev = CreateSampleEvent(capacity: 2);
        var memberId = Guid.NewGuid();

        var events = new Mock<IEventRepository>();
        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);

        var registrations = new Mock<IRegistrationRepository>();
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var uow = new Mock<IUnitOfWork>();

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

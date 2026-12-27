using EduHub.Domain.Entities;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc);

        // Act
        checkIn.Verify(utcNow);

        // Assert
        Assert.True(checkIn.IsVerified);
        Assert.Equal(utcNow, checkIn.CheckedInAt);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var firstTime = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc);
        checkIn.Verify(firstTime);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            checkIn.Verify(firstTime.AddMinutes(5)));
    }
}

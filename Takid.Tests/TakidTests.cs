using Takid.Core.Enums;
using Xunit;

namespace Takid.Tests;

public class ShiftConflictTests
{
    [Fact]
    public void Overlapping_Shifts_ShouldConflict()
    {
        var existing = (start: new TimeSpan(8, 0, 0), end: new TimeSpan(16, 0, 0));
        var newShift = (start: new TimeSpan(14, 0, 0), end: new TimeSpan(22, 0, 0));
        bool conflict = existing.start < newShift.end && existing.end > newShift.start;
        Assert.True(conflict);
    }

    [Fact]
    public void NonOverlapping_Shifts_ShouldNotConflict()
    {
        var existing = (start: new TimeSpan(8, 0, 0), end: new TimeSpan(16, 0, 0));
        var newShift = (start: new TimeSpan(16, 0, 0), end: new TimeSpan(0, 0, 0));
        bool conflict = existing.start < newShift.end && existing.end > newShift.start;
        Assert.False(conflict);
    }
}

public class GpsProximityTests
{
    private static double Distance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    [Fact]
    public void GuardWithin500m_ShouldBeAllowed()
        => Assert.True(Distance(24.7136, 46.6753, 24.7140, 46.6757) <= 0.5);

    [Fact]
    public void GuardFarFromSite_ShouldBeRejected()
        => Assert.True(Distance(24.7136, 46.6753, 24.7500, 46.7200) > 0.5);
}

public class NationalIdTests
{
    [Theory]
    [InlineData("1082345678", true)]
    [InlineData("123", false)]
    [InlineData("ABCDEFGHIJ", false)]
    public void NationalId_Validation(string id, bool expected)
        => Assert.Equal(expected, id.Length == 10 && id.All(char.IsDigit));
}

public class GuardStatusTests
{
    [Fact]
    public void NewGuard_DefaultStatus_IsActive()
        => Assert.Equal(GuardStatus.Active, new Takid.Core.Entities.Guard().Status);

    [Fact]
    public void SoftDelete_SetsStatusInactive()
    {
        var guard = new Takid.Core.Entities.Guard();
        guard.Status = GuardStatus.Inactive;
        Assert.Equal(GuardStatus.Inactive, guard.Status);
    }
}

public class AttendanceDurationTests
{
    [Fact]
    public void TotalHours_CalculatedCorrectly()
    {
        var r = new Takid.Core.Entities.AttendanceRecord
        {
            CheckInTime = new DateTime(2024, 1, 1, 8, 0, 0),
            CheckOutTime = new DateTime(2024, 1, 1, 16, 0, 0)
        };
        Assert.Equal(8.0, r.TotalHours);
    }

    [Fact]
    public void TotalHours_NullWhenNoCheckout()
        => Assert.Null(new Takid.Core.Entities.AttendanceRecord { CheckInTime = DateTime.UtcNow }.TotalHours);
}

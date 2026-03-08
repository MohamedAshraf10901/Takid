using Takid.Core.Enums;

namespace Takid.Core.Entities;

public class Site : BaseEntity
{
    public string SiteName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ShiftAssignment> ShiftAssignments { get; set; } = new List<ShiftAssignment>();
}

public class ShiftAssignment : BaseEntity
{
    public int GuardId { get; set; }
    public int SiteId { get; set; }
    public DateTime ShiftDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public ShiftStatus Status { get; set; } = ShiftStatus.Scheduled;

    public Guard Guard { get; set; } = null!;
    public Site Site { get; set; } = null!;
    public AttendanceRecord? AttendanceRecord { get; set; }
}

public class AttendanceRecord : BaseEntity
{
    public int ShiftAssignmentId { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public double CheckInLatitude { get; set; }
    public double CheckInLongitude { get; set; }
    public double? CheckOutLatitude { get; set; }
    public double? CheckOutLongitude { get; set; }
    public string? Notes { get; set; }

    public double? TotalHours => CheckOutTime.HasValue
        ? (CheckOutTime.Value - CheckInTime).TotalHours
        : null;

    public ShiftAssignment ShiftAssignment { get; set; } = null!;
}

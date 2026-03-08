namespace Takid.APIs.Dtos.Attendance;

public class AttendanceDto
{
    public int Id { get; set; }
    public int ShiftAssignmentId { get; set; }
    public string GuardName { get; set; } = string.Empty;
    public string SiteName { get; set; } = string.Empty;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public double? TotalHours { get; set; }
    public string? Notes { get; set; }
}

public class CheckInDto
{
    public int ShiftAssignmentId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Notes { get; set; }
}

public class CheckOutDto
{
    public int ShiftAssignmentId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}

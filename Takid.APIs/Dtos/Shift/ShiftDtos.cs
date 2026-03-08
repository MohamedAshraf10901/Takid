using Takid.Core.Enums;

namespace Takid.APIs.Dtos.Shift;

public class ShiftDto
{
    public int Id { get; set; }
    public int GuardId { get; set; }
    public string GuardName { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public DateTime ShiftDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public ShiftStatus Status { get; set; }
}

public class ShiftSummaryDto
{
    public int Id { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public DateTime ShiftDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class CreateShiftDto
{
    public int GuardId { get; set; }
    public int SiteId { get; set; }
    public DateTime ShiftDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}

using Takid.Core.Entities;
using Takid.Core.Specifications.Contract;

namespace Takid.Core.Specifications.Contract.AttendanceSpecs;

public class AttendanceReportSpecification : BaseSpecifications<AttendanceRecord>
{
    public AttendanceReportSpecification(DateTime? date, int? guardId, int? siteId)
        : base(a =>
            (!date.HasValue || a.ShiftAssignment.ShiftDate.Date == date.Value.Date) &&
            (!guardId.HasValue || a.ShiftAssignment.GuardId == guardId) &&
            (!siteId.HasValue || a.ShiftAssignment.SiteId == siteId))
    {
        AddInclude(a => a.ShiftAssignment);
        AddOrderByDesc(a => a.CheckInTime);
    }

    // Get by ShiftAssignmentId
    public AttendanceReportSpecification(int shiftAssignmentId)
        : base(a => a.ShiftAssignmentId == shiftAssignmentId)
    {
        AddInclude(a => a.ShiftAssignment);
    }
}

using Takid.Core.Entities;
using Takid.Core.Specifications.Contract;

namespace Takid.Core.Specifications.Contract.ShiftSpecs;

public class ShiftSpecParams
{
    public int? GuardId { get; set; }
    public int? SiteId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

public class ShiftWithDetailsSpecification : BaseSpecifications<ShiftAssignment>
{
    // Get shifts for a specific guard with date filter
    public ShiftWithDetailsSpecification(ShiftSpecParams specParams)
        : base(s =>
            (!specParams.GuardId.HasValue || s.GuardId == specParams.GuardId) &&
            (!specParams.From.HasValue || s.ShiftDate >= specParams.From) &&
            (!specParams.To.HasValue || s.ShiftDate <= specParams.To))
    {
        AddInclude(s => s.Guard);
        AddInclude(s => s.Site);
        AddOrderBy(s => s.ShiftDate);
    }

    // Get single shift by id with details
    public ShiftWithDetailsSpecification(int id) : base(s => s.Id == id)
    {
        AddInclude(s => s.Guard);
        AddInclude(s => s.Site);
        AddInclude(s => s.AttendanceRecord!);
    }
}

public class ShiftConflictSpecification : BaseSpecifications<ShiftAssignment>
{
    public ShiftConflictSpecification(int guardId, DateTime shiftDate, TimeSpan start, TimeSpan end, int? excludeId = null)
        : base(s =>
            s.GuardId == guardId &&
            s.ShiftDate == shiftDate &&
            s.StartTime < end &&
            s.EndTime > start &&
            (!excludeId.HasValue || s.Id != excludeId.Value))
    { }
}

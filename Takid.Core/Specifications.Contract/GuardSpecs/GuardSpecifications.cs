using Takid.Core.Entities;
using Takid.Core.Specifications.Contract;

namespace Takid.Core.Specifications.Contract.GuardSpecs;

public class GuardSpecParams
{
    public int PageIndex { get; set; } = 1;
    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 20 ? 20 : value;
    }
    public string? Search { get; set; }
    public string? Sort { get; set; }
}

// Spec for list with pagination + search
public class GuardWithFiltersSpecification : BaseSpecifications<Guard>
{
    public GuardWithFiltersSpecification(GuardSpecParams specParams)
        : base(g =>
            (string.IsNullOrEmpty(specParams.Search) || g.FullName.ToLower().Contains(specParams.Search.ToLower())))
    {
        AddInclude(g => g.ShiftAssignments);

        switch (specParams.Sort)
        {
            case "nameDesc": AddOrderByDesc(g => g.FullName); break;
            case "hireDate": AddOrderBy(g => g.HireDate); break;
            default: AddOrderBy(g => g.FullName); break;
        }

        ApplyPagination((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);
    }

    // Spec for count (pagination metadata)
    public GuardWithFiltersSpecification(string? search)
        : base(g =>
            (string.IsNullOrEmpty(search) || g.FullName.ToLower().Contains(search.ToLower())))
    { }
}

// Spec for single guard with assignments
public class GuardWithAssignmentsSpecification : BaseSpecifications<Guard>
{
    public GuardWithAssignmentsSpecification(int id) : base(g => g.Id == id)
    {
        AddInclude(g => g.ShiftAssignments);
    }
}

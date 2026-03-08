using System.Linq.Expressions;

namespace Takid.Core.Specifications.Contract;

public interface ISpecifications<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDesc { get; }
    int Skip { get; }
    int Take { get; }
    bool IsPaginationEnabled { get; }
}

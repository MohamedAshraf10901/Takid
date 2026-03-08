using System.Linq.Expressions;
using Takid.Core.Specifications.Contract;

namespace Takid.Core.Specifications.Contract;

public class BaseSpecifications<T> : ISpecifications<T>
{
    public Expression<Func<T, bool>>? Criteria { get; protected set; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();
    public Expression<Func<T, object>>? OrderBy { get; protected set; }
    public Expression<Func<T, object>>? OrderByDesc { get; protected set; }
    public int Skip { get; protected set; }
    public int Take { get; protected set; }
    public bool IsPaginationEnabled { get; protected set; }

    protected BaseSpecifications() { }

    protected BaseSpecifications(Expression<Func<T, bool>> criteriaExpression)
        => Criteria = criteriaExpression;

    protected void AddInclude(Expression<Func<T, object>> includeExpression)
        => Includes.Add(includeExpression);

    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        => OrderBy = orderByExpression;

    protected void AddOrderByDesc(Expression<Func<T, object>> orderByDescExpression)
        => OrderByDesc = orderByDescExpression;

    protected void ApplyPagination(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPaginationEnabled = true;
    }
}

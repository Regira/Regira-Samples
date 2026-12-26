using Regira.Entities.EFcore.Extensions;
using Regira.Entities.Keywords.Abstractions;
using Regira.Entities.QueryBuilders.Abstractions;

namespace QCredits.Api.Entities.CreditAllocations;

/// <summary>CreditAllocation has no text of its own: ?q= searches the employee it belongs to.</summary>
public class CreditAllocationQueryBuilder(IQKeywordHelper qHelper) : FilteredQueryBuilderBase<CreditAllocation, int, CreditAllocationSearchObject>
{
    public override IQueryable<CreditAllocation> Build(IQueryable<CreditAllocation> query, CreditAllocationSearchObject? so)
    {
        if (so == null) return query;
        if (so.EmployeeId?.Any() == true) query = query.Where(x => so.EmployeeId.Contains(x.EmployeeId));
        if (so.DepartmentId?.Any() == true) query = query.Where(x => so.DepartmentId.Contains(x.Employee!.DepartmentId));
        if (so.Year.HasValue) query = query.Where(x => x.Year == so.Year.Value);
        return query.FilterQ(qHelper.Parse(so.Q), x => x.Employee!.FirstName, x => x.Employee!.LastName, x => x.Employee!.Email);
    }
}

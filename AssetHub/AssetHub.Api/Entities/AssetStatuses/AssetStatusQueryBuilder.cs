using Regira.Entities.EFcore.Extensions;
using Regira.Entities.Keywords.Abstractions;
using Regira.Entities.QueryBuilders.Abstractions;

namespace AssetHub.Api.Entities.AssetStatuses;

/// <summary>AssetStatus has no NormalizedContent (a handful of rows), so the global ?q= filter does not apply: search the title here.</summary>
public class AssetStatusQueryBuilder(IQKeywordHelper qHelper) : FilteredQueryBuilderBase<AssetStatus, int, AssetStatusSearchObject>
{
    public override IQueryable<AssetStatus> Build(IQueryable<AssetStatus> query, AssetStatusSearchObject? so)
    {
        if (so?.Kind?.Any() == true) query = query.Where(x => so.Kind.Contains(x.Kind));
        return query.FilterQ(qHelper.Parse(so?.Q), x => x.Title);
    }
}

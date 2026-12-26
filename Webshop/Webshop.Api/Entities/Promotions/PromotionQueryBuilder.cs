using Regira.Entities.EFcore.Extensions;
using Regira.Entities.Keywords.Abstractions;
using Regira.Entities.QueryBuilders.Abstractions;

namespace Webshop.Api.Entities.Promotions;

/// <summary>Promotion has no NormalizedContent, so the global ?q= filter does not apply: search its texts here.</summary>
public class PromotionQueryBuilder(IQKeywordHelper qHelper) : FilteredQueryBuilderBase<Promotion, int, PromotionSearchObject>
{
    public override IQueryable<Promotion> Build(IQueryable<Promotion> query, PromotionSearchObject? so)
    {
        if (so?.Live == true)
            query = query.Where(x => x.IsActive).FilterIsActiveOn(DateTime.UtcNow);
        return query.FilterQ(qHelper.Parse(so?.Q), x => x.Title, x => x.Subtitle, x => x.Badge);
    }
}

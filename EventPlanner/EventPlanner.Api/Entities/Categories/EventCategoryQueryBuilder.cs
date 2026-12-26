using Regira.Entities.EFcore.Extensions;
using Regira.Entities.Keywords.Abstractions;
using Regira.Entities.Models;
using Regira.Entities.QueryBuilders.Abstractions;

namespace EventPlanner.Api.Entities.Categories;

/// <summary>EventCategory has no NormalizedContent, so the global ?q= filter does not apply: search the title here.</summary>
public class EventCategoryQueryBuilder(IQKeywordHelper qHelper) : FilteredQueryBuilderBase<EventCategory, int, SearchObject<int>>
{
    public override IQueryable<EventCategory> Build(IQueryable<EventCategory> query, SearchObject<int>? so)
        => query.FilterQ(qHelper.Parse(so?.Q), x => x.Title);
}

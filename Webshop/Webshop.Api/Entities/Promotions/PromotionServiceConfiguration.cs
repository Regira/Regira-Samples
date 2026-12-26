using Regira.Entities.DependencyInjection.ServiceCollections;
using Regira.Entities.DependencyInjection.ServiceCollections.Abstractions;
using Webshop.Api.Data;

namespace Webshop.Api.Entities.Promotions;

public static class PromotionServiceConfiguration
{
    public static EntityServiceCollection<WebshopDbContext> AddPromotions(this IEntityServiceCollection<WebshopDbContext> services)
        => services.For<Promotion, int, PromotionSearchObject>(e =>
        {
            e.AddFilter<PromotionQueryBuilder>();
            e.SortBy(query => query.OrderBy(x => x.SortOrder).ThenByDescending(x => x.Created));
        });
}

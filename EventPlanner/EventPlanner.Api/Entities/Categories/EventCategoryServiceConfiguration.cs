using EventPlanner.Api.Data;
using Regira.Entities.DependencyInjection.ServiceCollections;
using Regira.Entities.DependencyInjection.ServiceCollections.Abstractions;

namespace EventPlanner.Api.Entities.Categories;

public static class EventCategoryServiceConfiguration
{
    public static EntityServiceCollection<EventPlannerDbContext> AddEventCategories(this IEntityServiceCollection<EventPlannerDbContext> services)
        => services.For<EventCategory>(e =>
        {
            e.AddFilter<EventCategoryQueryBuilder>();
            e.SortBy(query => query.OrderBy(x => x.Title));
        });
}

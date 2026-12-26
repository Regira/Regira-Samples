using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;
using ShopMate.Api.Data;
using ShopMate.Api.Entities.Articles;
using ShopMate.Api.Entities.Categories;
using ShopMate.Api.Entities.Shoppers;
using ShopMate.Api.Entities.ShoppingLists;

namespace ShopMate.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Entity registrations:
    // | Entity          | Classification                           |
    // |-----------------|------------------------------------------|
    // | Shopper         | simple                                   |
    // | ShoppingList    | simple (+ SearchObject)                  |
    // | Category        | simple (+ SearchObject)                  |
    // | RelatedCategory | owned join via Category.Related()        |
    // | Article         | complex (typed SortBy + Includes)        |
    // | ArticleCategory | owned join via Article.Related()         |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
        => services
            .UseEntities<ShopMateDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
            })
            .AddShoppers()
            .AddShoppingLists()
            .AddCategories()
            .AddArticles();
}

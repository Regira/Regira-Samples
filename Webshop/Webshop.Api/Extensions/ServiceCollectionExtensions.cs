using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;
using Webshop.Api.Data;
using Webshop.Api.Entities.Brands;
using Webshop.Api.Entities.Categories;
using Webshop.Api.Entities.Orders;
using Webshop.Api.Entities.Products;
using Webshop.Api.Entities.Promotions;

namespace Webshop.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Entity registrations:
    // | Entity    | Classification                                   |
    // |-----------|--------------------------------------------------|
    // | Category  | simple                                           |
    // | Brand     | simple                                           |
    // | Promotion | simple (custom SearchObject)                     |
    // | Product   | complex (typed ProductSortBy)                    |
    // | Order     | complex (typed OrderSortBy + OrderIncludes)      |
    // | OrderLine | owned child via e.Related() on Order             |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
        => services
            .UseEntities<WebshopDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
                options.DefaultPageSize = 24;
            })
            .AddCategories()
            .AddBrands()
            .AddPromotions()
            .AddProducts()
            .AddOrders();
}

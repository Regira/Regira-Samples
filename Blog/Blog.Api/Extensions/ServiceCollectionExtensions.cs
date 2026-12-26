using Blog.Api.Data;
using Blog.Api.Entities.Categories;
using Blog.Api.Entities.Posts;
using Blog.Api.Entities.Tags;
using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;

namespace Blog.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Entity registrations:
    // | Entity       | Classification                          |
    // |--------------|-----------------------------------------|
    // | Category     | simple  (For<Category, int, SO>)        |
    // | Tag          | simple  (For<Tag, int, SO>)             |
    // | BlogPost     | complex (typed SortBy + Includes)       |
    // | BlogPostTag  | owned m2m join via e.Related()           |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
        => services
            .UseEntities<BlogDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
                options.DefaultPageSize = 24;
                options.MaxPageSize = 200;
            })
            .AddCategories()
            .AddTags()
            .AddBlogPosts();
}

using GeniusTest.Api.Data;
using GeniusTest.Api.Entities.Games;
using GeniusTest.Api.Entities.Questions;
using GeniusTest.Api.Entities.Reactions;
using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;

namespace GeniusTest.Api.Infrastructure;

public static class EntityServiceExtensions
{
    // Entity registrations:
    // | Entity         | Classification                              |
    // |----------------|---------------------------------------------|
    // | Question       | simple (For<Question, int, SearchObject>)   |
    // | QuestionOption | owned child via e.Related()                 |
    // | Reaction       | simple (For<Reaction, int, SearchObject>)   |
    // | Game           | complex (typed sort by score + includes)    |
    // | GameAnswer     | written by PlayService only                 |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
        => services
            .UseEntities<GeniusDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
            })
            .AddQuestions()
            .AddReactions()
            .AddGames();
}

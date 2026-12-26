using Fleet.Api.Data;
using Fleet.Api.Entities.Interventions;
using Fleet.Api.Entities.InterventionTypes;
using Fleet.Api.Entities.Invoices;
using Fleet.Api.Entities.Suppliers;
using Fleet.Api.Entities.Vehicles;
using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;

namespace Fleet.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Entity registrations:
    // | Entity                   | Classification                                   |
    // |--------------------------|--------------------------------------------------|
    // | InterventionType         | simple  For<T, int, SearchObject>                |
    // | Supplier                 | simple  For<T, int, SearchObject>                |
    // | SupplierInterventionType | owned join via Supplier.Related()                |
    // | Invoice                  | simple  For<T, int, SearchObject>                |
    // | Vehicle                  | complex (typed sort, fleet data table)           |
    // | Intervention             | complex (typed sort + Lines include)             |
    // | InterventionLine         | owned child via Intervention.Related()           |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
        => services
            .UseEntities<FleetDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
            })
            .AddInterventionTypes()
            .AddSuppliers()
            .AddInvoices()
            .AddVehicles()
            .AddInterventions();
}

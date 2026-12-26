using Regira.Entities.DependencyInjection.Extensions;
using Regira.Entities.Mapping.Mapster;
using RoomPlanner.Api.Data;
using RoomPlanner.Api.Entities.Buildings;
using RoomPlanner.Api.Entities.Employees;
using RoomPlanner.Api.Entities.Equipments;
using RoomPlanner.Api.Entities.Floors;
using RoomPlanner.Api.Entities.Reservations;
using RoomPlanner.Api.Entities.Rooms;
using RoomPlanner.Api.Services;

namespace RoomPlanner.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Entity registrations:
    // | Entity              | Classification                                   |
    // |---------------------|--------------------------------------------------|
    // | Building            | simple  For<Building>()                          |
    // | Floor               | simple  For<Floor, int, FloorSearchObject>()     |
    // | Equipment           | simple  For<Equipment>()                         |
    // | Employee            | simple  For<Employee, int, EmployeeSearchObject> |
    // | Room                | complex (RoomSortBy / RoomIncludes)              |
    // | Reservation         | complex (ReservationSortBy / ReservationIncludes)|
    // | RoomEquipment       | owned join via Room.Related()                    |
    // | ReservationRoom     | owned join via Reservation.Related()             |
    // | ReservationAttendee | owned join via Reservation.Related()             |
    public static IServiceCollection AddEntityServices(this IServiceCollection services)
    {
        services.AddScoped<WorkflowContext>();
        return services
            .UseEntities<AppDbContext>(options =>
            {
                options.UseDefaults();
                options.UseMapsterMapping();
            })
            .AddBuildings()
            .AddFloors()
            .AddEquipment()
            .AddEmployees()
            .AddRooms()
            .AddReservations();
    }
}

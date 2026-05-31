using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class OrganizersEndpoints
{
    public static RouteGroupBuilder MapOrganizersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/organizers").WithTags("Organizers");

        group.MapGet("/", async (IOrganizerService organizers, IMapper mapper) =>
            {
                var result = await organizers.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список организаторов")
            .Produces<IEnumerable<OrganizerResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{organizerId:guid}",
                async (Guid organizerId, IOrganizerService organizers, IMapper mapper) =>
            {
                var organizer = await organizers.GetByIdAsync(organizerId);
                return organizer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Организатор не найден." })
                    : Results.Ok(mapper.Map(organizer));
            })
            .WithSummary("Получить организатора по идентификатору")
            .Produces<OrganizerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateOrganizerRequest body, IOrganizerService organizers, IMapper mapper) =>
            {
                try
                {
                    var created = await organizers.AddAsync(body);
                    return Results.Created($"/api/organizers/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить организатора")
            .Produces<OrganizerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{organizerId:guid}",
                async (Guid organizerId, UpdateOrganizerRequest body, IOrganizerService organizers, IMapper mapper) =>
            {
                try
                {
                    var updated = await organizers.UpdateAsync(organizerId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Организатор не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить организатора")
            .Produces<OrganizerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{organizerId:guid}",
                async (Guid organizerId, IOrganizerService organizers) =>
            {
                try
                {
                    var deleted = await organizers.DeleteAsync(organizerId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Организатор не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить организатора")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class VenuesEndpoints
{
    public static RouteGroupBuilder MapVenuesEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/venues").WithTags("Venues");

        group.MapGet("/", async (IVenueService venues, IMapper mapper) =>
            {
                var result = await venues.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список площадок")
            .Produces<IEnumerable<VenueResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{venueId:guid}",
                async (Guid venueId, IVenueService venues, IMapper mapper) =>
            {
                var venue = await venues.GetByIdAsync(venueId);
                return venue is null
                    ? Results.NotFound(new ErrorResponse { Message = "Площадка не найдена." })
                    : Results.Ok(mapper.Map(venue));
            })
            .WithSummary("Получить площадку по идентификатору")
            .Produces<VenueResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateVenueRequest body, IVenueService venues, IMapper mapper) =>
            {
                try
                {
                    var created = await venues.AddAsync(body);
                    return Results.Created($"/api/venues/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить площадку")
            .Produces<VenueResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{venueId:guid}",
                async (Guid venueId, UpdateVenueRequest body, IVenueService venues, IMapper mapper) =>
            {
                try
                {
                    var updated = await venues.UpdateAsync(venueId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Площадка не найдена." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить площадку")
            .Produces<VenueResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{venueId:guid}",
                async (Guid venueId, IVenueService venues) =>
            {
                try
                {
                    var deleted = await venues.DeleteAsync(venueId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Площадка не найдена." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить площадку")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

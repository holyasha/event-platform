using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class EventsEndpoints
{
    public static RouteGroupBuilder MapEventsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/events").WithTags("Events");

        group.MapGet("/", async (IEventService events, IMapper mapper) =>
            {
                var result = await events.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список мероприятий")
            .Produces<IEnumerable<EventResponse>>(StatusCodes.Status200OK);

        group.MapGet("/search",
                async (string? name, Guid? venueId, Guid? organizerId, string? status,
                       IEventService events, IMapper mapper) =>
            {
                var result = await events.SearchAsync(name, venueId, organizerId, status);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Поиск мероприятий по параметрам")
            .Produces<IEnumerable<EventResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{eventId:guid}",
                async (Guid eventId, IEventService events, IMapper mapper) =>
            {
                var evt = await events.GetByIdAsync(eventId);
                return evt is null
                    ? Results.NotFound(new ErrorResponse { Message = "Мероприятие не найдено." })
                    : Results.Ok(mapper.Map(evt));
            })
            .WithSummary("Получить мероприятие по идентификатору")
            .Produces<EventResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateEventRequest body, IEventService events, IMapper mapper) =>
            {
                try
                {
                    var created = await events.AddAsync(body);
                    return Results.Created($"/api/events/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить мероприятие")
            .Produces<EventResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{eventId:guid}",
                async (Guid eventId, UpdateEventRequest body, IEventService events, IMapper mapper) =>
            {
                try
                {
                    var updated = await events.UpdateAsync(eventId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Мероприятие не найдено." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить мероприятие")
            .Produces<EventResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{eventId:guid}",
                async (Guid eventId, IEventService events) =>
            {
                try
                {
                    var deleted = await events.DeleteAsync(eventId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Мероприятие не найдено." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить мероприятие")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

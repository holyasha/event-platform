using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class TicketCategoriesEndpoints
{
    public static RouteGroupBuilder MapTicketCategoriesEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/ticket-categories").WithTags("Ticket Categories");

        group.MapGet("/", async (ITicketCategoryService categories, IMapper mapper) =>
            {
                var result = await categories.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список всех категорий билетов")
            .Produces<IEnumerable<TicketCategoryResponse>>(StatusCodes.Status200OK);

        group.MapGet("/by-event/{eventId:guid}",
                async (Guid eventId, ITicketCategoryService categories, IMapper mapper) =>
            {
                var result = await categories.GetByEventIdAsync(eventId);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить категории билетов для мероприятия")
            .Produces<IEnumerable<TicketCategoryResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{categoryId:guid}",
                async (Guid categoryId, ITicketCategoryService categories, IMapper mapper) =>
            {
                var category = await categories.GetByIdAsync(categoryId);
                return category is null
                    ? Results.NotFound(new ErrorResponse { Message = "Категория билета не найдена." })
                    : Results.Ok(mapper.Map(category));
            })
            .WithSummary("Получить категорию билета по идентификатору")
            .Produces<TicketCategoryResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateTicketCategoryRequest body, ITicketCategoryService categories, IMapper mapper) =>
            {
                try
                {
                    var created = await categories.AddAsync(body);
                    return Results.Created($"/api/ticket-categories/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить категорию билета")
            .Produces<TicketCategoryResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{categoryId:guid}",
                async (Guid categoryId, UpdateTicketCategoryRequest body, ITicketCategoryService categories, IMapper mapper) =>
            {
                try
                {
                    var updated = await categories.UpdateAsync(categoryId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Категория билета не найдена." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить категорию билета")
            .Produces<TicketCategoryResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{categoryId:guid}",
                async (Guid categoryId, ITicketCategoryService categories) =>
            {
                try
                {
                    var deleted = await categories.DeleteAsync(categoryId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Категория билета не найдена." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить категорию билета")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

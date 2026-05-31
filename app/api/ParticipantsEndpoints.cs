using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class ParticipantsEndpoints
{
    public static RouteGroupBuilder MapParticipantsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/participants").WithTags("Participants");

        group.MapGet("/", async (IParticipantService participants, IMapper mapper) =>
            {
                var result = await participants.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список участников")
            .Produces<IEnumerable<ParticipantResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{participantId:guid}",
                async (Guid participantId, IParticipantService participants, IMapper mapper) =>
            {
                var participant = await participants.GetByIdAsync(participantId);
                return participant is null
                    ? Results.NotFound(new ErrorResponse { Message = "Участник не найден." })
                    : Results.Ok(mapper.Map(participant));
            })
            .WithSummary("Получить участника по идентификатору")
            .Produces<ParticipantResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{participantId:guid}/bonus",
                async (Guid participantId, IParticipantService participants, IMapper mapper) =>
            {
                var participant = await participants.GetByIdAsync(participantId);
                return participant is null
                    ? Results.NotFound(new ErrorResponse { Message = "Участник не найден." })
                    : Results.Ok(mapper.MapBonus(participant));
            })
            .WithSummary("Получить информацию о бонусах участника")
            .Produces<ParticipantBonusResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateParticipantRequest body, IParticipantService participants, IMapper mapper) =>
            {
                try
                {
                    var created = await participants.AddAsync(body);
                    return Results.Created($"/api/participants/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить участника")
            .Produces<ParticipantResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{participantId:guid}",
                async (Guid participantId, UpdateParticipantRequest body, IParticipantService participants, IMapper mapper) =>
            {
                try
                {
                    var updated = await participants.UpdateAsync(participantId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Участник не найден." })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить участника")
            .Produces<ParticipantResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{participantId:guid}",
                async (Guid participantId, IParticipantService participants) =>
            {
                try
                {
                    var deleted = await participants.DeleteAsync(participantId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Участник не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить участника")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

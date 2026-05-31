using event_platform.dto;
using event_platform.dto.request;
using event_platform.dto.response;
using event_platform.interfaces;

namespace event_platform.api;

public static class BookingsEndpoints
{
    public static RouteGroupBuilder MapBookingsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/bookings").WithTags("Bookings");

        group.MapGet("/", async (IBookingService bookings, IMapper mapper) =>
            {
                var result = await bookings.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список всех бронирований")
            .Produces<IEnumerable<BookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{bookingId:guid}",
                async (Guid bookingId, IBookingService bookings, IMapper mapper) =>
            {
                var booking = await bookings.GetByIdAsync(bookingId);
                return booking is null
                    ? Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." })
                    : Results.Ok(mapper.Map(booking));
            })
            .WithSummary("Получить бронирование по идентификатору")
            .Produces<BookingResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/by-participant/{participantId:guid}",
                async (Guid participantId, IBookingService bookings, IMapper mapper) =>
            {
                var result = await bookings.GetByParticipantIdAsync(participantId);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить историю бронирований участника")
            .Produces<IEnumerable<BookingResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{bookingId:guid}/ticket",
                async (Guid bookingId, IBookingService bookings, ITicketService tickets) =>
            {
                var booking = await bookings.GetByIdAsync(bookingId);
                if (booking is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." });
                }

                if (booking.Status != "Active")
                {
                    return Results.BadRequest(new ErrorResponse
                    {
                        Message = "Электронный билет доступен только для активных бронирований."
                    });
                }

                var ticket = tickets.BuildTicket(booking);
                return Results.File(ticket.Content, ticket.ContentType, ticket.FileName);
            })
            .WithSummary("Скачать электронный билет")
            .Produces(StatusCodes.Status200OK, contentType: "text/plain")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("/", async (CreateBookingRequest body, IBookingService bookings, IMapper mapper) =>
            {
                try
                {
                    var created = await bookings.CreateAsync(body);
                    return Results.Created($"/api/bookings/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать бронирование")
            .Produces<BookingResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("/{bookingId:guid}/cancel",
                async (Guid bookingId, IBookingService bookings) =>
            {
                try
                {
                    var cancelled = await bookings.CancelAsync(bookingId);
                    return cancelled
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Бронирование не найдено." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отменить бронирование")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}

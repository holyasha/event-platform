using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class BookingService(EventPlatformDbContext db, IBonusService bonusService) : IBookingService
{
    public async Task<IReadOnlyList<Booking>> GetAllAsync()
        => await db.Bookings
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<Booking?> GetByIdAsync(Guid id)
        => await db.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IReadOnlyList<Booking>> GetByParticipantIdAsync(Guid participantId)
        => await db.Bookings
            .AsNoTracking()
            .Where(x => x.ParticipantId == participantId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<Booking> CreateAsync(CreateBookingRequest request)
    {
        if (request.TicketCategoryIds.Count == 0)
        {
            throw new ArgumentException("Список категорий билетов не должен быть пустым.");
        }

        var participant = await db.Participants.FirstOrDefaultAsync(x => x.Id == request.ParticipantId);
        if (participant is null)
        {
            throw new InvalidOperationException("Участник не найден.");
        }

        var evt = await db.Events.FirstOrDefaultAsync(x => x.Id == request.EventId);
        if (evt is null)
        {
            throw new InvalidOperationException("Мероприятие не найдено.");
        }

        var seatsNeeded = request.TicketCategoryIds.Count;
        var availableSeats = evt.TotalSeats - evt.BookedSeats;

        if (seatsNeeded > availableSeats)
        {
            throw new InvalidOperationException(
                $"Недостаточно свободных мест. Доступно: {availableSeats}, запрошено: {seatsNeeded}.");
        }

        var groupedCategoryIds = request.TicketCategoryIds
            .GroupBy(x => x)
            .ToDictionary(g => g.Key, g => g.Count());

        var categories = await db.TicketCategories
            .Where(x => groupedCategoryIds.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var pair in groupedCategoryIds)
        {
            var category = categories.FirstOrDefault(x => x.Id == pair.Key);
            if (category is null)
            {
                throw new InvalidOperationException($"Категория билета {pair.Key} не найдена.");
            }

            if (category.EventId != request.EventId)
            {
                throw new InvalidOperationException(
                    $"Категория билета \"{category.Name}\" не принадлежит выбранному мероприятию.");
            }

            if (category.AvailableTickets < pair.Value)
            {
                throw new InvalidOperationException(
                    $"Недостаточно билетов в категории \"{category.Name}\". Доступно: {category.AvailableTickets}.");
            }
        }

        foreach (var pair in groupedCategoryIds)
        {
            var category = categories.First(x => x.Id == pair.Key);
            category.AvailableTickets -= pair.Value;
        }

        evt.BookedSeats += seatsNeeded;

        var prices = categories.ToDictionary(x => x.Id, x => x.Price);
        var totalCost = request.TicketCategoryIds.Sum(categoryId => prices[categoryId]);
        var earnedPoints = bonusService.CalculateEarnedPoints(totalCost);
        bonusService.AddPoints(participant, earnedPoints);

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            ParticipantId = participant.Id,
            ParticipantName = participant.FullName,
            EventId = evt.Id,
            EventName = evt.Name,
            TicketCategoryIds = request.TicketCategoryIds.ToArray(),
            TotalCost = totalCost,
            SeatsBooked = seatsNeeded,
            EarnedBonusPoints = earnedPoints,
            CreatedAtUtc = DateTime.UtcNow,
            Status = "Active"
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        return booking;
    }

    public async Task<bool> CancelAsync(Guid id)
    {
        var booking = await db.Bookings.FirstOrDefaultAsync(x => x.Id == id);
        if (booking is null)
        {
            return false;
        }

        if (booking.Status == "Cancelled")
        {
            throw new InvalidOperationException("Бронирование уже отменено.");
        }

        var participant = await db.Participants.FirstAsync(x => x.Id == booking.ParticipantId);
        bonusService.RemovePoints(participant, booking.EarnedBonusPoints);

        var evt = await db.Events.FirstAsync(x => x.Id == booking.EventId);
        evt.BookedSeats -= booking.SeatsBooked;

        await RestoreTicketsForCategoryIdsAsync(booking.TicketCategoryIds);

        booking.Status = "Cancelled";
        await db.SaveChangesAsync();
        return true;
    }

    private async Task RestoreTicketsForCategoryIdsAsync(Guid[] categoryIds)
    {
        if (categoryIds.Length == 0)
        {
            return;
        }

        var distinct = categoryIds.Distinct().ToList();
        var categories = await db.TicketCategories
            .Where(x => distinct.Contains(x.Id))
            .ToListAsync();

        foreach (var cid in categoryIds)
        {
            var category = categories.First(x => x.Id == cid);
            category.AvailableTickets += 1;
        }
    }
}

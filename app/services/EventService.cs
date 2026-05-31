using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class EventService(EventPlatformDbContext db) : IEventService
{
    public async Task<IReadOnlyList<Event>> GetAllAsync()
        => await db.Events
            .AsNoTracking()
            .OrderByDescending(x => x.StartDateUtc)
            .ToListAsync();

    public async Task<Event?> GetByIdAsync(Guid id)
        => await db.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IReadOnlyList<Event>> SearchAsync(string? name, Guid? venueId, Guid? organizerId, string? status)
    {
        var query = db.Events.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(x => x.Name.Contains(name));
        }

        if (venueId.HasValue)
        {
            query = query.Where(x => x.VenueId == venueId.Value);
        }

        if (organizerId.HasValue)
        {
            query = query.Where(x => x.OrganizerId == organizerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        return await query.OrderByDescending(x => x.StartDateUtc).ToListAsync();
    }

    public async Task<Event> AddAsync(CreateEventRequest request)
    {
        ValidateEventFields(request.Name, request.StartDateUtc, request.EndDateUtc, request.TotalSeats);

        var venue = await db.Venues.FirstOrDefaultAsync(x => x.Id == request.VenueId);
        if (venue is null)
        {
            throw new InvalidOperationException("Площадка не найдена.");
        }

        if (request.TotalSeats > venue.Capacity)
        {
            throw new InvalidOperationException(
                $"Количество мест ({request.TotalSeats}) превышает вместимость площадки ({venue.Capacity}).");
        }

        var organizerExists = await db.Organizers.AnyAsync(x => x.Id == request.OrganizerId);
        if (!organizerExists)
        {
            throw new InvalidOperationException("Организатор не найден.");
        }

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Events.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Мероприятие с идентификатором {id} уже существует.");
        }

        var entity = new Event
        {
            Id = id,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            VenueId = request.VenueId,
            OrganizerId = request.OrganizerId,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            TotalSeats = request.TotalSeats,
            BookedSeats = 0,
            Status = "Planned"
        };

        db.Events.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Event?> UpdateAsync(Guid id, UpdateEventRequest request)
    {
        ValidateEventFields(request.Name, request.StartDateUtc, request.EndDateUtc, request.TotalSeats);

        var entity = await db.Events.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        var venue = await db.Venues.FirstOrDefaultAsync(x => x.Id == request.VenueId);
        if (venue is null)
        {
            throw new InvalidOperationException("Площадка не найдена.");
        }

        if (request.TotalSeats > venue.Capacity)
        {
            throw new InvalidOperationException(
                $"Количество мест ({request.TotalSeats}) превышает вместимость площадки ({venue.Capacity}).");
        }

        if (request.TotalSeats < entity.BookedSeats)
        {
            throw new InvalidOperationException(
                $"Нельзя уменьшить количество мест ниже уже забронированных ({entity.BookedSeats}).");
        }

        var organizerExists = await db.Organizers.AnyAsync(x => x.Id == request.OrganizerId);
        if (!organizerExists)
        {
            throw new InvalidOperationException("Организатор не найден.");
        }

        entity.Name = request.Name.Trim();
        entity.Description = request.Description.Trim();
        entity.VenueId = request.VenueId;
        entity.OrganizerId = request.OrganizerId;
        entity.StartDateUtc = request.StartDateUtc;
        entity.EndDateUtc = request.EndDateUtc;
        entity.TotalSeats = request.TotalSeats;
        entity.Status = request.Status;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Events.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var hasBookings = await db.Bookings.AnyAsync(b => b.EventId == id && b.Status == "Active");
        if (hasBookings)
        {
            throw new InvalidOperationException(
                "Нельзя удалить мероприятие: есть активные бронирования.");
        }

        db.Events.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateEventFields(string name, DateTime startDate, DateTime endDate, int totalSeats)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название мероприятия не должно быть пустым.");
        }

        if (endDate <= startDate)
        {
            throw new ArgumentException("Дата окончания должна быть позже даты начала.");
        }

        if (totalSeats <= 0)
        {
            throw new ArgumentException("Количество мест должно быть положительным числом.");
        }
    }
}

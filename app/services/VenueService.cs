using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class VenueService(EventPlatformDbContext db) : IVenueService
{
    public async Task<IReadOnlyList<Venue>> GetAllAsync()
        => await db.Venues
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<Venue?> GetByIdAsync(Guid id)
        => await db.Venues
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Venue> AddAsync(CreateVenueRequest request)
    {
        ValidateVenueFields(request.Name, request.Address, request.Capacity);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Venues.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Площадка с идентификатором {id} уже существует.");
        }

        var entity = new Venue
        {
            Id = id,
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Capacity = request.Capacity,
            Description = request.Description.Trim()
        };

        db.Venues.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Venue?> UpdateAsync(Guid id, UpdateVenueRequest request)
    {
        ValidateVenueFields(request.Name, request.Address, request.Capacity);

        var entity = await db.Venues.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Address = request.Address.Trim();
        entity.Capacity = request.Capacity;
        entity.Description = request.Description.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Venues.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var usedInEvent = await db.Events.AnyAsync(e => e.VenueId == id);
        if (usedInEvent)
        {
            throw new InvalidOperationException(
                "Нельзя удалить площадку: она используется в одном или нескольких мероприятиях.");
        }

        db.Venues.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateVenueFields(string name, string address, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название площадки не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("Адрес площадки не должен быть пустым.");
        }

        if (capacity <= 0)
        {
            throw new ArgumentException("Вместимость площадки должна быть положительным числом.");
        }
    }
}

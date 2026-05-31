using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class TicketCategoryService(EventPlatformDbContext db) : ITicketCategoryService
{
    public async Task<IReadOnlyList<TicketCategory>> GetAllAsync()
        => await db.TicketCategories
            .AsNoTracking()
            .OrderBy(x => x.EventId)
            .ThenBy(x => x.Name)
            .ToListAsync();

    public async Task<IReadOnlyList<TicketCategory>> GetByEventIdAsync(Guid eventId)
        => await db.TicketCategories
            .AsNoTracking()
            .Where(x => x.EventId == eventId)
            .OrderBy(x => x.Price)
            .ToListAsync();

    public async Task<TicketCategory?> GetByIdAsync(Guid id)
        => await db.TicketCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<TicketCategory> AddAsync(CreateTicketCategoryRequest request)
    {
        ValidateTicketCategoryFields(request.Name, request.Price, request.AvailableTickets);

        var eventExists = await db.Events.AnyAsync(x => x.Id == request.EventId);
        if (!eventExists)
        {
            throw new InvalidOperationException("Мероприятие не найдено.");
        }

        var id = request.Id ?? Guid.NewGuid();
        if (await db.TicketCategories.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Категория билета с идентификатором {id} уже существует.");
        }

        var entity = new TicketCategory
        {
            Id = id,
            EventId = request.EventId,
            Name = request.Name.Trim(),
            Price = request.Price,
            AvailableTickets = request.AvailableTickets,
            Description = request.Description.Trim()
        };

        db.TicketCategories.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<TicketCategory?> UpdateAsync(Guid id, UpdateTicketCategoryRequest request)
    {
        ValidateTicketCategoryFields(request.Name, request.Price, request.AvailableTickets);

        var entity = await db.TicketCategories.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Price = request.Price;
        entity.AvailableTickets = request.AvailableTickets;
        entity.Description = request.Description.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.TicketCategories.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var usedInBooking = await db.Bookings.AnyAsync(b => b.TicketCategoryIds.Contains(id));
        if (usedInBooking)
        {
            throw new InvalidOperationException(
                "Нельзя удалить категорию билета: она используется в одном или нескольких бронированиях.");
        }

        db.TicketCategories.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateTicketCategoryFields(string name, decimal price, int availableTickets)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название категории билета не должно быть пустым.");
        }

        if (price < 0)
        {
            throw new ArgumentException("Цена не может быть отрицательной.");
        }

        if (availableTickets < 0)
        {
            throw new ArgumentException("Количество доступных билетов не может быть отрицательным.");
        }
    }
}

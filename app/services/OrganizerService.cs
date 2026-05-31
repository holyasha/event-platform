using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class OrganizerService(EventPlatformDbContext db) : IOrganizerService
{
    public async Task<IReadOnlyList<Organizer>> GetAllAsync()
        => await db.Organizers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<Organizer?> GetByIdAsync(Guid id)
        => await db.Organizers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Organizer> AddAsync(CreateOrganizerRequest request)
    {
        ValidateOrganizerFields(request.Name, request.Email);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Organizers.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Организатор с идентификатором {id} уже существует.");
        }

        var entity = new Organizer
        {
            Id = id,
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            Description = request.Description.Trim()
        };

        db.Organizers.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Organizer?> UpdateAsync(Guid id, UpdateOrganizerRequest request)
    {
        ValidateOrganizerFields(request.Name, request.Email);

        var entity = await db.Organizers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Name = request.Name.Trim();
        entity.Email = request.Email.Trim();
        entity.Phone = request.Phone.Trim();
        entity.Description = request.Description.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Organizers.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var usedInEvent = await db.Events.AnyAsync(e => e.OrganizerId == id);
        if (usedInEvent)
        {
            throw new InvalidOperationException(
                "Нельзя удалить организатора: он связан с одним или несколькими мероприятиями.");
        }

        db.Organizers.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateOrganizerFields(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название организатора не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email организатора не должен быть пустым.");
        }
    }
}

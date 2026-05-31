using Microsoft.EntityFrameworkCore;
using event_platform.database;
using event_platform.dto.request;
using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class ParticipantService(EventPlatformDbContext db) : IParticipantService
{
    public async Task<IReadOnlyList<Participant>> GetAllAsync()
        => await db.Participants
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

    public async Task<Participant?> GetByIdAsync(Guid id)
        => await db.Participants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Participant> AddAsync(CreateParticipantRequest request)
    {
        ValidateParticipantFields(request.FullName, request.Email);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Participants.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Участник с идентификатором {id} уже существует.");
        }

        var entity = new Participant
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            BonusPoints = 0
        };

        db.Participants.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Participant?> UpdateAsync(Guid id, UpdateParticipantRequest request)
    {
        ValidateParticipantFields(request.FullName, request.Email);

        var entity = await db.Participants.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.FullName = request.FullName.Trim();
        entity.Email = request.Email.Trim();
        entity.Phone = request.Phone.Trim();
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Participants.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var hasBookings = await db.Bookings.AnyAsync(b => b.ParticipantId == id);
        if (hasBookings)
        {
            throw new InvalidOperationException(
                "Нельзя удалить участника: у него есть бронирования.");
        }

        db.Participants.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateParticipantFields(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя участника не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email участника не должен быть пустым.");
        }
    }
}

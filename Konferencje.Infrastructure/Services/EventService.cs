using Konferencje.Application.Interfaces;
using Konferencje.Domain.Entities;
using Konferencje.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Konferencje.Infrastructure.Services;

public class EventService : IEventService
{
    private readonly AppDbContext _context;

    public EventService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Event>> GetAllAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .OrderBy(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Event> CreateAsync(Event newEvent)
    {
        ArgumentNullException.ThrowIfNull(newEvent);

        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();

        return newEvent;
    }
}

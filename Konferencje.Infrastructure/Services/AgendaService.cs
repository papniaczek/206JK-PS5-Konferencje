using Konferencje.Application.Interfaces;
using Konferencje.Domain.Entities;
using Konferencje.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Konferencje.Infrastructure.Services;

public class AgendaService : IAgendaService
{
    private readonly AppDbContext _context;

    public AgendaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AgendaSession>> GetByEventIdAsync(int eventId)
    {
        return await _context.AgendaSessions
            .AsNoTracking()
            .Include(a => a.Speaker)
            .Include(a => a.Room)
            .Where(a => a.EventId == eventId)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
    }
}
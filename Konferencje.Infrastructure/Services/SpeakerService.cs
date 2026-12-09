using Konferencje.Application.Interfaces;
using Konferencje.Domain.Entities;
using Konferencje.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Konferencje.Infrastructure.Services;

public class SpeakerService : ISpeakerService
{
    private readonly AppDbContext _context;

    public SpeakerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Speaker>> GetAllAsync()
    {
        return await _context.Speakers
            .OrderBy(s => s.Surname)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Speaker?> GetByIdAsync(int id)
    {
        return await _context.Speakers.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Speaker>> SearchAsync(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetAllAsync();

        var q = query.Trim().ToLower();

        return await _context.Speakers
            .Where(s =>
                s.Name.ToLower().Contains(q) ||
                s.Surname.ToLower().Contains(q) ||
                s.Company.ToLower().Contains(q))
            .OrderBy(s => s.Surname)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }
}
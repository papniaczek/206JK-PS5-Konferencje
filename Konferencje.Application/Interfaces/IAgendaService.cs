using Konferencje.Domain.Entities;

namespace Konferencje.Application.Interfaces;

public interface IAgendaService
{
    Task<List<AgendaSession>> GetByEventIdAsync(int eventId);
}
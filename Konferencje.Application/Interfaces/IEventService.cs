using Konferencje.Domain.Entities;

namespace Konferencje.Application.Interfaces;

public interface IEventService
{
    Task<IEnumerable<Event>> GetAllAsync();
    Task<Event?> GetByIdAsync(int id);
    Task<Event> CreateAsync(Event newEvent);
}

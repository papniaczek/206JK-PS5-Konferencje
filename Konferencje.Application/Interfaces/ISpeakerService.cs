using Konferencje.Domain.Entities;
namespace Konferencje.Application.Interfaces;

public interface ISpeakerService
{
    Task<List<Speaker>> GetAllAsync();
    Task<Speaker?> GetByIdAsync(int id);
    Task<List<Speaker>> SearchAsync(string? query);
}
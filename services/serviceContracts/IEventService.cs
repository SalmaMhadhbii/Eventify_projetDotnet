
using Eventify_projetDotnet.Models;

namespace Eventify_projetDotnet.Services.ServiceContracts
{
    public interface IEventService
    {
        Task<List<Event>> GetAllAsync();
        Task<Event?> GetByIdAsync(int id);
        Task CreateAsync(Event newEvent);
        Task UpdateAsync(Event updatedEvent);
        Task DeleteAsync(int id);
    }
}

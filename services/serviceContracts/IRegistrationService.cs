using Eventify_projetDotnet.Models;

namespace Eventify_projetDotnet.Services.ServiceContracts
{
    public interface IRegistrationService
    {
        Task<List<Registration>> GetAllAsync(string? search = null, int? eventId = null, string? status = null);
        Task<Registration?> GetByIdAsync(int id);
        Task<bool> AddAsync(Registration registration);
        Task<bool> UpdateAsync(Registration registration);
        Task<bool> DeleteAsync(int id);
        Task<bool> IsAlreadyRegisteredAsync(int eventId, int participantId);
        Task<int> GetConfirmedCountAsync(int eventId);
    }
}
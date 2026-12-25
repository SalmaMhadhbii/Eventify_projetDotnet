
using Eventify_projetDotnet.Models;

namespace Eventify_projetDotnet.Services.ServiceContracts
{
    public interface IParticipantService
    {
        Task<List<Participant>> GetAllAsync(string? search = null);

        Task<Participant?> GetByIdAsync(int id);

        Task CreateAsync(Participant participant);

        Task UpdateAsync(Participant participant);

        Task<bool> DeleteAsync(int id);

        Task<bool> IsEmailUniqueAsync(string email, int? excludedId = null);
    }
}

using System.Data;
using Eventify_projetDotnet.Data;
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Services.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly ApplicationDbContext _context;

        public RegistrationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Registration>> GetAllAsync(string? search = null, int? eventId = null, string? status = null)
        {
            var query = _context.Registrations
                .Include(r => r.Event)
                .Include(r => r.Participant)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r => r.Participant!.FullName.Contains(term)
                                      || r.Event!.Title.Contains(term));
            }

            if (eventId.HasValue)
                query = query.Where(r => r.EventId == eventId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(r => r.Status == status);

            return await query.OrderByDescending(r => r.RegistrationDate).ToListAsync();
        }

        public async Task<Registration?> GetByIdAsync(int id)
        {
            return await _context.Registrations
                .Include(r => r.Event)
                .Include(r => r.Participant)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> AddAsync(Registration registration)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var ev = await _context.Events.FindAsync(registration.EventId)
                ?? throw new InvalidOperationException("Événement introuvable.");

            if (!await _context.Participants.AnyAsync(p => p.Id == registration.ParticipantId))
                throw new InvalidOperationException("Participant introuvable.");

            if (ev.EndDate < DateTime.Now)
                throw new InvalidOperationException("Cet événement est terminé.");

            if (await IsAlreadyRegisteredAsync(registration.EventId, registration.ParticipantId))
                throw new InvalidOperationException("Ce participant est déjà inscrit à cet événement.");

            if (registration.Status == "Confirmed" && await GetConfirmedCountAsync(ev.Id) >= ev.Capacity)
                throw new InvalidOperationException("La capacité de l’événement est atteinte.");

            registration.RegistrationDate = DateTime.Now;
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }

        // Seul le statut est modifiable
        public async Task<bool> UpdateAsync(Registration registration)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var existing = await GetByIdAsync(registration.Id);
            if (existing == null) return false;

            var ev = existing.Event!;

            // Réactiver une inscription annulée revient à s'inscrire de nouveau
            if (existing.Status == "Cancelled" && registration.Status != "Cancelled")
            {
                if (ev.EndDate < DateTime.Now)
                    throw new InvalidOperationException("Cet événement est terminé.");

                if (await IsAlreadyRegisteredAsync(existing.EventId, existing.ParticipantId))
                    throw new InvalidOperationException("Ce participant a déjà une inscription active.");
            }

            if (registration.Status == "Confirmed" && existing.Status != "Confirmed"
                && await GetConfirmedCountAsync(ev.Id) >= ev.Capacity)
                throw new InvalidOperationException("La capacité de l’événement est atteinte.");

            existing.Status = registration.Status;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration == null) return false;

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<bool> IsAlreadyRegisteredAsync(int eventId, int participantId)
        {
            return _context.Registrations.AnyAsync(r => r.EventId == eventId
                && r.ParticipantId == participantId && r.Status != "Cancelled");
        }

        public Task<int> GetConfirmedCountAsync(int eventId)
        {
            return _context.Registrations.CountAsync(r => r.EventId == eventId && r.Status == "Confirmed");
        }
    }
}
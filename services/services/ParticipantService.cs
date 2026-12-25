
using Eventify_projetDotnet.Data;
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Services.Services
{
    public class ParticipantService : IParticipantService
    {
        private readonly ApplicationDbContext _context;

        public ParticipantService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Afficher tous les participants avec recherche facultative
        public async Task<List<Participant>> GetAllAsync(string? search = null)
{
    var query = _context.Participants.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        string term = search.Trim();

        query = query.Where(p =>
            EF.Functions.Like(p.FullName, $"%{term}%") ||
            EF.Functions.Like(p.Email, $"%{term}%") ||
            (p.Phone != null && EF.Functions.Like(p.Phone, $"%{term}%"))
        );
    }

    return await query
        .OrderBy(p => p.FullName)
        .ToListAsync();
}

        // Récupérer un participant par son Id
        public async Task<Participant?> GetByIdAsync(int id)
        {
            return await _context.Participants
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Vérifier l'unicité de l'email
        public async Task<bool> IsEmailUniqueAsync(
            string email, int? excludedId = null)
        {
            string normalizedEmail = email.Trim().ToLower();

            return !await _context.Participants.AnyAsync(p =>
                p.Email.ToLower() == normalizedEmail &&
                (!excludedId.HasValue || p.Id != excludedId.Value));
        }

        // Ajouter un participant
        public async Task CreateAsync(Participant participant)
        {
            participant.FullName = participant.FullName.Trim();
            participant.Email = participant.Email.Trim();

            if (!await IsEmailUniqueAsync(participant.Email))
            {
                throw new InvalidOperationException(
                    "Cette adresse email est déjà utilisée.");
            }

            _context.Participants.Add(participant);
            await _context.SaveChangesAsync();
        }

        // Modifier un participant
        public async Task UpdateAsync(Participant participant)
        {
            var existing = await _context.Participants
                .FirstOrDefaultAsync(p => p.Id == participant.Id);

            if (existing == null)
            {
                throw new KeyNotFoundException("Participant introuvable.");
            }

            participant.FullName = participant.FullName.Trim();
            participant.Email = participant.Email.Trim();

            if (!await IsEmailUniqueAsync(participant.Email, participant.Id))
            {
                throw new InvalidOperationException(
                    "Cette adresse email est déjà utilisée.");
            }

            existing.FullName = participant.FullName;
            existing.Email = participant.Email;
            existing.Phone = participant.Phone?.Trim();

            await _context.SaveChangesAsync();
        }

        // Supprimer un participant
        public async Task<bool> DeleteAsync(int id)
        {
            var participant = await _context.Participants
                .FirstOrDefaultAsync(p => p.Id == id);

            if (participant == null)
            {
                return false;
            }

            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}

using Eventify_projetDotnet.Data;
using Eventify_projetDotnet.Services.ServiceContracts;
using Eventify_projetDotnet.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Services.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetStatisticsAsync()
        {
            var now = DateTime.Now;
            var registrations = _context.Registrations;

            return new DashboardViewModel
            {
                TotalEvents = await _context.Events.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalParticipants = await _context.Participants.CountAsync(),
                TotalRegistrations = await registrations.CountAsync(),
                ConfirmedRegistrations = await registrations.CountAsync(r => r.Status == "Confirmed"),
                PendingRegistrations = await registrations.CountAsync(r => r.Status == "Pending"),
                CancelledRegistrations = await registrations.CountAsync(r => r.Status == "Cancelled"),
                UpcomingEvents = await _context.Events.CountAsync(e => e.StartDate > now),
                CompletedEvents = await _context.Events.CountAsync(e => e.EndDate < now),
                NextEvents = await _context.Events
                    .Where(e => e.StartDate > now)
                    .OrderBy(e => e.StartDate)
                    .Take(5)
                    .ToListAsync(),
                LatestRegistrations = await registrations
                    .Include(r => r.Event)
                    .Include(r => r.Participant)
                    .OrderByDescending(r => r.RegistrationDate)
                    .Take(5)
                    .ToListAsync()
            };
        }
    }
}

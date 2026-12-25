using Eventify_projetDotnet.Models;

namespace Eventify_projetDotnet.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalCategories { get; set; }
        public int TotalParticipants { get; set; }
        public int TotalRegistrations { get; set; }
        public int ConfirmedRegistrations { get; set; }
        public int PendingRegistrations { get; set; }
        public int CancelledRegistrations { get; set; }
        public int UpcomingEvents { get; set; }
        public int CompletedEvents { get; set; }
        public List<Event> NextEvents { get; set; } = new();
        public List<Registration> LatestRegistrations { get; set; } = new();
    }
}

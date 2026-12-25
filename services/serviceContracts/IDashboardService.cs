using Eventify_projetDotnet.ViewModels;

namespace Eventify_projetDotnet.Services.ServiceContracts
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetStatisticsAsync();
    }
}

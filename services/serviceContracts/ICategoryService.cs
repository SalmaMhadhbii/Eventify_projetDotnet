
using Eventify_projetDotnet.Models;

namespace Eventify_projetDotnet.Services.ServiceContracts
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        Task CreateAsync(Category category);

        Task UpdateAsync(Category category);

        Task<bool> DeleteAsync(int id);

        Task<bool> IsNameUniqueAsync(
            string name,
            int? excludedId = null
        );
    }
}

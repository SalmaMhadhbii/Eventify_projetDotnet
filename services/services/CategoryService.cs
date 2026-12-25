
using Eventify_projetDotnet.Data;
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Services.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Récupérer toutes les catégories
       public async Task<List<Category>> GetAllAsync()
{
    return await _context.Categories
        .Include(c => c.Events)
        .OrderBy(c => c.Name)
        .ToListAsync();
}

        // Récupérer une catégorie avec ses événements
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Events)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Vérifier si le nom est unique
        public async Task<bool> IsNameUniqueAsync(
            string name,
            int? excludedId = null)
        {
            string normalizedName = name.Trim().ToLower();

            return !await _context.Categories.AnyAsync(c =>
                c.Name.ToLower() == normalizedName &&
                (!excludedId.HasValue || c.Id != excludedId.Value)
            );
        }

        // Ajouter une catégorie
        public async Task CreateAsync(Category category)
        {
            category.Name = category.Name.Trim();

            if (!await IsNameUniqueAsync(category.Name))
            {
                throw new InvalidOperationException(
                    "Une catégorie avec ce nom existe déjà."
                );
            }

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();
        }

        // Modifier une catégorie
        public async Task UpdateAsync(Category category)
        {
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == category.Id);

            if (existingCategory == null)
            {
                throw new KeyNotFoundException(
                    "Catégorie introuvable."
                );
            }

            category.Name = category.Name.Trim();

            if (!await IsNameUniqueAsync(
                category.Name,
                category.Id))
            {
                throw new InvalidOperationException(
                    "Une catégorie avec ce nom existe déjà."
                );
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            await _context.SaveChangesAsync();
        }

        // Supprimer une catégorie
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Events)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Catégorie inexistante ou utilisée
            if (category == null || category.Events.Any())
            {
                return false;
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

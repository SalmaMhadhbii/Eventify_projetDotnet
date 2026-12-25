
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace Eventify_projetDotnet.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /Category
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();

            return View(categories);
        }

        // GET: /Category/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: /Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            category.Name = category.Name?.Trim() ?? string.Empty;

            if (ModelState.IsValid)
            {
                bool isUnique = await _categoryService
                    .IsNameUniqueAsync(category.Name);

                if (!isUnique)
                {
                    ModelState.AddModelError(
                        "Name",
                        "Ce nom de catégorie existe déjà."
                    );

                    return View(category);
                }

                await _categoryService.CreateAsync(category);

                TempData["Success"] =
                    "La catégorie a été créée avec succès.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // GET: /Category/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: /Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            category.Name = category.Name?.Trim() ?? string.Empty;

            if (ModelState.IsValid)
            {
                bool isUnique = await _categoryService
                    .IsNameUniqueAsync(category.Name, category.Id);

                if (!isUnique)
                {
                    ModelState.AddModelError(
                        "Name",
                        "Ce nom de catégorie existe déjà."
                    );

                    return View(category);
                }

                await _categoryService.UpdateAsync(category);

                TempData["Success"] =
                    "La catégorie a été modifiée avec succès.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // GET: /Category/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: /Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _categoryService.DeleteAsync(id);

            if (!deleted)
            {
                TempData["Error"] =
                    "Impossible de supprimer cette catégorie : " +
                    "elle est inexistante ou utilisée par des événements.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] =
                "La catégorie a été supprimée avec succès.";

            return RedirectToAction(nameof(Index));
        }
    }
}

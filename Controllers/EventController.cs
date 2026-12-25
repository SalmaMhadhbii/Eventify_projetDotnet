using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventService _eventService;
        private readonly ICategoryService _categoryService;

        public EventController(
            IEventService eventService,
            ICategoryService categoryService)
        {
            _eventService = eventService;
            _categoryService = categoryService;
        }

        // Charger les catégories pour les listes déroulantes
        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name"
            );
        }

        // GET: Event
        public async Task<IActionResult> Index(
            string? searchString,
            string? sortOrder,
            int pageNumber = 1)
        {
            int pageSize = 5;

            int totalEvents = await _eventService.GetTotalCountAsync(searchString);

            int totalPages = (int)Math.Ceiling((double)totalEvents / pageSize);

            ViewData["TotalEvents"] = totalEvents;

            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (totalPages > 0 && pageNumber > totalPages)
            {
                pageNumber = totalPages;
            }

            var events = await _eventService.GetAllAsync(
                searchString,
                sortOrder,
                pageNumber,
                pageSize
            );

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["CurrentPage"] = pageNumber;
            ViewData["TotalPages"] = totalPages;

            return View(events);
        }

        // GET: Event/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var eventDetails = await _eventService.GetByIdAsync(id);

            if (eventDetails == null)
            {
                return NotFound();
            }

            return View(eventDetails);
        }

        // GET: Event/Create
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();

            return View();
        }

        // POST: Event/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event newEvent)
        {
            if (newEvent.EndDate <= newEvent.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "La date de fin doit être après la date de début."
                );
            }

            // Vérifier que la catégorie sélectionnée existe
            var category = await _categoryService.GetByIdAsync(newEvent.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Veuillez sélectionner une catégorie valide."
                );
            }

            if (ModelState.IsValid)
            {
                await _eventService.CreateAsync(newEvent);

                TempData["Success"] = "Event created successfully!";

                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();

            return View(newEvent);
        }

        // GET: Event/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var eventToEdit = await _eventService.GetByIdAsync(id);

            if (eventToEdit == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();

            return View(eventToEdit);
        }

        // POST: Event/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event updatedEvent)
        {
            if (id != updatedEvent.Id)
            {
                return BadRequest();
            }

            if (updatedEvent.EndDate <= updatedEvent.StartDate)
            {
                ModelState.AddModelError(
                    "EndDate",
                    "La date de fin doit être après la date de début."
                );
            }

            // Vérifier que la catégorie sélectionnée existe
            var category = await _categoryService.GetByIdAsync(updatedEvent.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Veuillez sélectionner une catégorie valide."
                );
            }

            if (ModelState.IsValid)
            {
                await _eventService.UpdateAsync(updatedEvent);

                TempData["Success"] = "Event updated successfully!";

                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();

            return View(updatedEvent);
        }

        // GET: Event/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var eventToDelete = await _eventService.GetByIdAsync(id);

            if (eventToDelete == null)
            {
                return NotFound();
            }

            return View(eventToDelete);
        }

        // POST: Event/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventToDelete = await _eventService.GetByIdAsync(id);

            if (eventToDelete == null)
            {
                return NotFound();
            }

            try
             {
                  await _eventService.DeleteAsync(id);
             }
            catch (DbUpdateException)
           {
            TempData["Error"] = "Suppression impossible : cet événement a des inscriptions.";
             return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Event deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
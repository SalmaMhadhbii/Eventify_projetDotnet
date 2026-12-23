
using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace Eventify_projetDotnet.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        // GET: Event
        public async Task<IActionResult> Index()
        {
            var events = await _eventService.GetAllAsync();
            return View(events);
        }

        // GET: /Event/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var eventDetails = await _eventService.GetByIdAsync(id);

            if (eventDetails == null)
            {
                return NotFound();
            }

            return View(eventDetails);
        }

        
        // GET: /Event/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Event/Create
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

            if (ModelState.IsValid)
            //ModelState.IsValid : vérifie les règles de validation définies dans Event.cs.
            {
                await _eventService.CreateAsync(newEvent);

                return RedirectToAction(nameof(Index));
            }

            return View(newEvent);
        }



        // GET: /Event/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var eventToEdit = await _eventService.GetByIdAsync(id);

            if (eventToEdit == null)
            {
                return NotFound();
            }

            return View(eventToEdit);
        }

        // POST: /Event/Edit/5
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

            if (ModelState.IsValid)
            {
                await _eventService.UpdateAsync(updatedEvent);

                return RedirectToAction(nameof(Index));
            }

            return View(updatedEvent);
        }



        // GET: /Event/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var eventToDelete = await _eventService.GetByIdAsync(id);

            if (eventToDelete == null)
            {
                return NotFound();
            }

            return View(eventToDelete);
        }

        // POST: /Event/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventToDelete = await _eventService.GetByIdAsync(id);

            if (eventToDelete == null)
            {
                return NotFound();
            }

            await _eventService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }




    }
}

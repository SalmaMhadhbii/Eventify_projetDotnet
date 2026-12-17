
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


    }
}

using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Eventify_projetDotnet.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Eventify_projetDotnet.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IRegistrationService _registrations;
        private readonly IEventService _events;
        private readonly IParticipantService _participants;

        public RegistrationController(IRegistrationService registrations,
            IEventService events, IParticipantService participants)
        {
            _registrations = registrations;
            _events = events;
            _participants = participants;
        }

        public async Task<IActionResult> Index(string? search, int? eventId, string? status)
        {
            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.EventId = eventId;
            ViewBag.Events = await _events.GetAllAsync(null, null, 1, int.MaxValue);
            return View(await _registrations.GetAllAsync(search, eventId, status));
        }

        public async Task<IActionResult> Details(int id)
        {
            var registration = await _registrations.GetByIdAsync(id);
            return registration == null ? NotFound() : View(registration);
        }

        public async Task<IActionResult> Create()
        {
            var model = new RegistrationCreateViewModel();
            await LoadListsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistrationCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _registrations.AddAsync(new Registration
                    {
                        EventId = model.EventId,
                        ParticipantId = model.ParticipantId,
                        Status = model.Status
                    });
                    TempData["Success"] = "Inscription ajoutée avec succès !";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadListsAsync(model);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var registration = await _registrations.GetByIdAsync(id);
            return registration == null ? NotFound() : View(registration);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string status)
        {
            if (status is not ("Pending" or "Confirmed" or "Cancelled"))
                return BadRequest();

            try
            {
                var updated = await _registrations.UpdateAsync(
                    new Registration { Id = id, Status = status });
                if (!updated) return NotFound();

                TempData["Success"] = "Inscription modifiée avec succès !";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var registration = await _registrations.GetByIdAsync(id);
            return registration == null ? NotFound() : View(registration);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _registrations.DeleteAsync(id)) return NotFound();

            TempData["Success"] = "Inscription supprimée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadListsAsync(RegistrationCreateViewModel model)
        {
            var events = await _events.GetAllAsync(null, null, 1, int.MaxValue);
            model.Events = events.Where(e => e.EndDate >= DateTime.Now)
                .Select(e => new SelectListItem(e.Title, e.Id.ToString())).ToList();

            var participants = await _participants.GetAllAsync();
            model.Participants = participants
                .Select(p => new SelectListItem($"{p.FullName} ({p.Email})", p.Id.ToString())).ToList();
        }
    }
}


using Eventify_projetDotnet.Models;
using Eventify_projetDotnet.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify_projetDotnet.Controllers
{
    public class ParticipantController : Controller
    {
        private readonly IParticipantService _participantService;

        public ParticipantController(IParticipantService participantService)
        {
            _participantService = participantService;
        }

        // GET: Participant
        // Afficher la liste des participants avec recherche
        public async Task<IActionResult> Index(string? search)
        {
            var participants = await _participantService.GetAllAsync(search);

            ViewBag.Search = search;

            return View(participants);
        }

        // GET: Participant/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var participant = await _participantService.GetByIdAsync(id.Value);

            if (participant == null)
                return NotFound();

            return View(participant);
        }

        // GET: Participant/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Participant/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Participant participant)
        {
            if (!ModelState.IsValid)
                return View(participant);

            if (!await _participantService.IsEmailUniqueAsync(participant.Email))
            {
                ModelState.AddModelError(
                    nameof(participant.Email),
                    "Cette adresse email est déjà utilisée."
                );

                return View(participant);
            }

            try
            {
                await _participantService.CreateAsync(participant);

                TempData["Success"] = "Participant ajouté avec succès !";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(participant.Email), ex.Message);
                return View(participant);
            }
        }

        // GET: Participant/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var participant = await _participantService.GetByIdAsync(id.Value);

            if (participant == null)
                return NotFound();

            return View(participant);
        }

        // POST: Participant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Participant participant)
        {
            if (id != participant.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(participant);

            if (!await _participantService.IsEmailUniqueAsync(
                participant.Email, participant.Id))
            {
                ModelState.AddModelError(
                    nameof(participant.Email),
                    "Cette adresse email est déjà utilisée."
                );

                return View(participant);
            }

            try
            {
                await _participantService.UpdateAsync(participant);

                TempData["Success"] = "Participant modifié avec succès !";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(participant.Email), ex.Message);
                return View(participant);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // GET: Participant/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var participant = await _participantService.GetByIdAsync(id.Value);

            if (participant == null)
                return NotFound();

            return View(participant);
        }

                // POST: Participant/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted;

            try
            {
                deleted = await _participantService.DeleteAsync(id);
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Suppression impossible : ce participant a des inscriptions.";
                return RedirectToAction(nameof(Index));
            }

            if (!deleted)
                return NotFound();

            TempData["Success"] = "Participant supprimé avec succès !";

            return RedirectToAction(nameof(Index));
        }
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Eventify_projetDotnet.ViewModels
{
    public class RegistrationCreateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un événement.")]
        public int EventId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un participant.")]
        public int ParticipantId { get; set; }

        [Required]
        [RegularExpression("Pending|Confirmed|Cancelled", ErrorMessage = "Statut invalide.")]
        public string Status { get; set; } = "Pending";

        public List<SelectListItem> Events { get; set; } = new();
        public List<SelectListItem> Participants { get; set; } = new();
    }
}

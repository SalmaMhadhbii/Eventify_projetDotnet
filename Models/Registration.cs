using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Eventify_projetDotnet.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un événement.")]
        public int EventId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un participant.")]
        public int ParticipantId { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Required, StringLength(30)]
        [RegularExpression("Pending|Confirmed|Cancelled", ErrorMessage = "Statut invalide.")]
        public string Status { get; set; } = "Pending";

        [ValidateNever]
        public Event? Event { get; set; }

        [ValidateNever]
        public Participant? Participant { get; set; }
    }
}
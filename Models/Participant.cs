
using System.ComponentModel.DataAnnotations;

namespace Eventify_projetDotnet.Models
{
    public class Participant
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom complet est obligatoire.")]
        [StringLength(150, ErrorMessage = "Le nom ne doit pas dépasser 150 caractères.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse email valide.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Veuillez saisir un numéro de téléphone valide.")]
        [StringLength(20)]
        public string? Phone { get; set; }

        // Relation avec les inscriptions
        // public ICollection<Registration> Registrations { get; set; }
        //     = new List<Registration>();
    }
}

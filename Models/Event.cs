using System.ComponentModel.DataAnnotations;

namespace Eventify_projetDotnet.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le lieu est obligatoire.")]
        [StringLength(150)]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire.")]
        public DateTime EndDate { get; set; }

        [Range(1, 10000,
            ErrorMessage = "La capacité doit être supérieure à zéro.")]
        public int Capacity { get; set; }

        public string? ImageUrl { get; set; }

        // Clé étrangère vers Category
        public int CategoryId { get; set; }

        // Navigation vers Category
        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public Category? Category { get; set; }

        // Navigation vers les inscriptions
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
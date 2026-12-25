
using System.ComponentModel.DataAnnotations;

namespace Eventify_projetDotnet.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est obligatoire.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500,
            ErrorMessage = "La description ne doit pas dépasser 500 caractères.")]
        public string? Description { get; set; }

        // Relation : une catégorie peut contenir plusieurs événements
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}



using System.ComponentModel.DataAnnotations;

namespace Ticketsystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]  // Maximale Länge für den Titel
        public string Title { get; set; }

        [Required]
        [MaxLength(200)]  // Maximale Länge für die Beschreibung
        public string Description { get; set; }

        [Range(1, 10)]  // Beispiel: Punkte müssen zwischen 1 und 100 liegen
        public int Points { get; set; }

        [Required]
        [MaxLength(50)]  // Maximale Länge für den Status
        public string Status { get; set; }

        public string UserId { get; set; }
        public int? SprintId { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Ticketsystem.Models
{
    public class Sprint
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]  // Maximale Länge für den Sprintnamen
        public string Name { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public SprintStatus Status { get; set; } // Status als Enum
        public List<Ticket> Tickets { get; set; }
    }
}
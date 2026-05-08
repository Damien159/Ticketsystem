using System.ComponentModel.DataAnnotations;

namespace Ticketsystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]  // Maximale Länge für den Benutzernamen
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public List<Ticket> Tickets { get; set; } // Beziehung zu Tickets
    }
}
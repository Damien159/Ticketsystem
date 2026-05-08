using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ticketsystem.Models;  // Dein Ticket-Modell importieren

namespace Ticketsystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Füge DbSet<Ticket> hinzu, um Tickets in der Datenbank zu verwalten
        public DbSet<Ticket> Tickets { get; set; }  // DbSet für Tickets
        public DbSet<Sprint> Sprints { get; set; }  // DbSet für Sprints

    }
}
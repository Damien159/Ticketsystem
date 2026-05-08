using Microsoft.EntityFrameworkCore;
using Ticketsystem.Data;
using Ticketsystem.Models;

namespace Ticketsystem.Services
{
    public class SprintService : ISprintService
    {
        private readonly ApplicationDbContext _context;

        public SprintService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Sprint>> GetAllSprintsAsync()
        {
            return await _context.Sprints.Include(s => s.Tickets).ToListAsync();
        }

        public async Task<Sprint> GetSprintByIdAsync(int id)
        {
            return await _context.Sprints
                                 .Include(s => s.Tickets)  // Tickets einschließen
                                 .FirstOrDefaultAsync(s => s.Id == id);  // Sucht den ersten oder default wert es wird fix was zurückgegben und er nimmt als erste first 
        }


        public async Task CreateSprintAsync(Sprint sprint)
        {
            _context.Sprints.Add(sprint);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSprintAsync(Sprint sprint)
        {
            _context.Sprints.Update(sprint);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSprintAsync(int id)
        {
            var sprint = await _context.Sprints.FindAsync(id);
            if (sprint != null)
            {
                _context.Sprints.Remove(sprint);
                await _context.SaveChangesAsync();
            }
        }
    }
}
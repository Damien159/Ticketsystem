using Ticketsystem.Models;

namespace Ticketsystem.Services
{
    public interface ISprintService
    {
        Task<IEnumerable<Sprint>> GetAllSprintsAsync();
        Task<Sprint> GetSprintByIdAsync(int id);
        Task CreateSprintAsync(Sprint sprint);
        Task UpdateSprintAsync(Sprint sprint);
        Task DeleteSprintAsync(int id);
    }
}
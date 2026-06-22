//This defines the contract of what operations are allowed on our data layer:
using ProTask.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProTask.Repositories
{
    public interface ITaskRepository
    {
        Task<ProjectTask?> GetByIdAsync(int id);
        Task<IEnumerable<ProjectTask>> GetAllByUserIdAsync(string userId);
        Task<ProjectTask> CreateAsync(ProjectTask task);
        Task UpdateAsync(ProjectTask task);
        Task DeleteAsync(ProjectTask task);
    }
}
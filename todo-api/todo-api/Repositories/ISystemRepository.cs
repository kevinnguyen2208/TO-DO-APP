using todo_api.Models;

namespace todo_api.Repositories
{
    public interface ISystemRepository
    {
        Task<TaskDetails[]> GetAllTasks();
        Task<bool> AddTask(TaskDetails task);
        Task<bool> DeleteTasks(Guid[] ids);
    }
}

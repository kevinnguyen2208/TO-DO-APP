using todo_api.Models;

namespace todo_api.Services
{
    public interface ISystemService
    {
        Task<TaskDetails[]> GetAllTasks();
        Task<bool> AddTask(TaskDetails task);
        Task<bool> DeleteTasks(Guid[] ids);
    }
}

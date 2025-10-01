using todo_api.Models;
using todo_api.Repositories;

namespace todo_api.Services
{
    public class SystemService : ISystemService
    {
        private readonly ISystemRepository _systemRepository;
        public SystemService(ISystemRepository systemRepository)
        {
            _systemRepository = systemRepository;
        }

        public async Task<TaskDetails[]> GetAllTasks()
        {
            return await _systemRepository.GetAllTasks();
        }

        public async Task<bool> AddTask(TaskDetails task)
        {
            // Validation if needed
            return await _systemRepository.AddTask(task);
        }

        public async Task<bool> DeleteTasks(Guid[] ids)
        {
            return await _systemRepository.DeleteTasks(ids);
        }
    }
}

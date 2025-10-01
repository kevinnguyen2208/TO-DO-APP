using Microsoft.EntityFrameworkCore;
using todo_api.Data;
using todo_api.Models;

namespace todo_api.Repositories
{
    public class SystemRepository : ISystemRepository
    {
        private readonly AppDbContext _context;

        public SystemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskDetails[]> GetAllTasks()
        {
            return await _context.Tasks
                .OrderByDescending(t => t.CreatedOn)
                .ToArrayAsync();
        }

        public async Task<bool> AddTask(TaskDetails task)
        {
            try
            {
                // Ensure the task has a valid ID
                if (task.Id == Guid.Empty)
                {
                    task.Id = Guid.NewGuid();
                }

                // Set creation timestamp if not already set
                if (task.CreatedOn == default)
                {
                    task.CreatedOn = DateTime.UtcNow;
                }

                await _context.Tasks.AddAsync(task);
                var result = await _context.SaveChangesAsync();

                return result > 0;
            }
            catch (Exception)
            {
                // Log the exception in a real application
                return false;
            }
        }

        public async Task<bool> DeleteTasks(Guid[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                return false;
            }

            try
            {
                // Only fetch the entities we need to delete
                var tasksToDelete = await _context.Tasks
                    .Where(t => ids.Contains(t.Id))
                    .ToListAsync();

                if (tasksToDelete.Count == 0)
                {
                    return false;
                }

                _context.Tasks.RemoveRange(tasksToDelete);
                var result = await _context.SaveChangesAsync();

                return result > 0;
            }
            catch (Exception)
            {
                // Log the exception in a real application
                return false;
            }
        }
    }
}

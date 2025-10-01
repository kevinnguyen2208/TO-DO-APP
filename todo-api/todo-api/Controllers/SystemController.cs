using Microsoft.AspNetCore.Mvc;
using todo_api.Models;
using todo_api.Services;

namespace todo_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly ISystemService _systemService;

        public SystemController(ISystemService systemService)
        {
            _systemService = systemService;
        }

        [HttpGet]
        public async Task<TaskDetails[]> GetAllTasks()
        {
            return await _systemService.GetAllTasks();
        }

        [HttpPost("add")]
        public async Task<bool> AddTask([FromBody] TaskDetails task)
        {
            return await _systemService.AddTask(task);
        }

        [HttpPost("delete")]
        public async Task<bool> RemoveTasks([FromBody] Guid[] ids)
        {
            return await _systemService.DeleteTasks(ids);
        }
    }
}

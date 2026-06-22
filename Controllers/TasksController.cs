using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProTask.DTOs;
using ProTask.Models;
using ProTask.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;

        // Controller depends purely on the interface abstraction, not the concrete database layout
        public TasksController(ITaskRepository repo)
        {
            _repo = repo;
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult<ProjectTask>> CreateTask([FromBody] CreateTaskDto dto)
        {
            var task = new ProjectTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                AssignedToUserId = dto.AssignedToUserId,
                DueDate = dto.DueDate,
                Status = "Pending"
            };

            await _repo.CreateAsync(task);
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        // GET: api/tasks/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectTask>> GetTaskById(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return NotFound($"Task with ID {id} not found.");
            return Ok(task);
        }

        // GET: api/tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectTask>>> GetAllTasks([FromQuery] string userId)
        {
            if (string.IsNullOrEmpty(userId)) return BadRequest("UserId parameter is required.");

            var tasks = await _repo.GetAllByUserIdAsync(userId);
            return Ok(tasks);
        }

        // PUT: api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            if (id != dto.Id) return BadRequest("URL ID mismatch with body ID.");

            var existingTask = await _repo.GetByIdAsync(id);
            if (existingTask == null) return NotFound($"Task with ID {id} not found.");

            existingTask.Title = dto.Title;
            existingTask.Description = dto.Description;
            existingTask.Status = dto.Status;
            existingTask.Priority = dto.Priority;
            existingTask.DueDate = dto.DueDate;

            try
            {
                await _repo.UpdateAsync(existingTask);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (await _repo.GetByIdAsync(id) == null) return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return NotFound($"Task with ID {id} not found.");

            await _repo.DeleteAsync(task);
            return NoContent();
        }
    }
}
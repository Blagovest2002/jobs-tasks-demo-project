using Microsoft.AspNetCore.Mvc;
using TaskJobsApi.DTOs;
using TaskJobsApi.Models;
using TaskJobsApi.Services;

namespace TaskJobsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repo;
        public TasksController(ITaskRepository repo) => _repo = repo;

        // GET /api/tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            var result = items.Select(t =>
                new TaskDto(t.Id, t.Title, t.Description, t.Status, t.CreatedAt, t.UpdatedAt));
            return Ok(result);
        }

        // POST /api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required");

            var created = await _repo.CreateAsync(new TaskItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim()
            });

            var result = new TaskDto(created.Id, created.Title, created.Description,
                                     created.Status, created.CreatedAt, created.UpdatedAt);

            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }

        // PUT /api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskDto dto)
        {
            var existing = await _repo.GetAsync(id);
            if (existing is null) return NotFound();

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Status = dto.Status;

            var ok = await _repo.UpdateAsync(existing);
            return ok ? NoContent() : NotFound();
        }

        // DELETE /api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _repo.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}

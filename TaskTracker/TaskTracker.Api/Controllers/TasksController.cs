using Microsoft.AspNetCore.Mvc;
using TaskTracker.Core.Entity;
using TaskTracker.Core.Interfaces;
using TaskTracker.Core.DTOs;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repository;

        public TasksController(ITaskRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetAll() => Ok(_repository.GetAll());

        [HttpPost]
        public ActionResult<TaskItem> Add([FromBody] TaskItemDto dto)
        {
            var task = new TaskItem(dto.Title, dto.Description);
            _repository.Add(task);
            return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
        }

        // ADD THIS METHOD
        [HttpPatch("{id}/complete")]
        public IActionResult Complete(Guid id)
        {
            var task = _repository.GetById(id);
            if (task == null) return NotFound();

            task.MarkComplete();
            _repository.Update(task);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var task = _repository.GetById(id);
            if (task == null) return NotFound();

            _repository.Delete(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] TaskItemDto dto)
        {
            var task = _repository.GetById(id);
            if (task == null) return NotFound();

            // Create a new updated version
            var updatedTask = new TaskItem(dto.Title, dto.Description);
            typeof(TaskItem).GetProperty("Id")?.SetValue(updatedTask, id);
            if (task.IsCompleted) updatedTask.MarkComplete();

            _repository.Update(updatedTask);
            return NoContent();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using TodoApp.Api.Models.Dto;
using TodoApp.Api.Services;

namespace TodoApp.Api.Controllers
{
    /// <summary>
    /// TodoタスクのREST APIコントローラー
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? sortField,
            [FromQuery] string? sortDirection)
        {
            var items = await _todoService.GetAllAsync(status, priority, sortField, sortDirection);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDto>> GetById(int id)
        {
            var item = await _todoService.GetByIdAsync(id);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create(CreateTodoDto dto)
        {
            var item = await _todoService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TodoItemDto>> Update(int id, UpdateTodoDto dto)
        {
            var item = await _todoService.UpdateAsync(id, dto);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _todoService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "タスクが見つかりません。" });
            return NoContent();
        }

        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult<TodoItemDto>> ToggleComplete(int id)
        {
            var item = await _todoService.ToggleCompleteAsync(id);
            if (item == null)
                return NotFound(new { message = "タスクが見つかりません。" });
            return Ok(item);
        }
    }
}
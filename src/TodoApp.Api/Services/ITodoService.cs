using TodoApp.Api.Models.Dto;

namespace TodoApp.Api.Services
{
    /// <summary>
    /// Todoサービスのインターフェース（レガシーTodoRepositoryの6メソッドに対応）
    /// </summary>
    public interface ITodoService
    {
        Task<IEnumerable<TodoItemDto>> GetAllAsync(string? status, string? priority, string? sortField, string? sortDirection);
        Task<TodoItemDto?> GetByIdAsync(int id);
        Task<TodoItemDto> CreateAsync(CreateTodoDto dto);
        Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto);
        Task<bool> DeleteAsync(int id);
        Task<TodoItemDto?> ToggleCompleteAsync(int id);
    }
}
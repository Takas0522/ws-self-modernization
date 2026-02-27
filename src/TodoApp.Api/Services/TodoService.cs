using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using TodoApp.Api.Models.Dto;

namespace TodoApp.Api.Services
{
    /// <summary>
    /// Todoサービス実装（レガシーのTodoRepository + コードビハインドのロジックを集約）
    /// フィルタリングはLINQ統一方式に改善（レガシーの二段階フィルタを解消）
    /// </summary>
    public class TodoService : ITodoService
    {
        private readonly TodoDbContext _context;

        public TodoService(TodoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoItemDto>> GetAllAsync(
            string? status, string? priority, string? sortField, string? sortDirection)
        {
            IQueryable<TodoItem> query = _context.TodoItems;

            // ステータスフィルタ
            if (!string.IsNullOrEmpty(status))
            {
                query = status.ToLower() switch
                {
                    "completed" => query.Where(t => t.IsCompleted),
                    "incomplete" => query.Where(t => !t.IsCompleted),
                    _ => query
                };
            }

            // 優先度フィルタ（LINQ統一方式に改善）
            if (!string.IsNullOrEmpty(priority))
            {
                query = priority.ToLower() switch
                {
                    "low" => query.Where(t => t.Priority == Priority.Low),
                    "medium" => query.Where(t => t.Priority == Priority.Medium),
                    "high" => query.Where(t => t.Priority == Priority.High),
                    _ => query
                };
            }

            // ソート（createdAtは常にDESC - BR-16）
            bool isDescending = string.Equals(sortDirection, "DESC", StringComparison.OrdinalIgnoreCase);

            query = (sortField?.ToLower()) switch
            {
                "priority" => isDescending
                    ? query.OrderByDescending(t => t.Priority)
                    : query.OrderBy(t => t.Priority),
                "duedate" => isDescending
                    ? query.OrderByDescending(t => t.DueDate)
                    : query.OrderBy(t => t.DueDate),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var items = await query.ToListAsync();
            return items.Select(MapToDto);
        }

        public async Task<TodoItemDto?> GetByIdAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            return item != null ? MapToDto(item) : null;
        }

        public async Task<TodoItemDto> CreateAsync(CreateTodoDto dto)
        {
            var item = new TodoItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim(),
                CreatedAt = DateTime.Now,
                DueDate = dto.DueDate,
                Priority = (Priority)dto.Priority,
                IsCompleted = false
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        public async Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return null;

            item.Title = dto.Title.Trim();
            item.Description = dto.Description?.Trim();
            item.DueDate = dto.DueDate;
            item.Priority = (Priority)dto.Priority;

            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TodoItemDto?> ToggleCompleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return null;

            item.IsCompleted = !item.IsCompleted;
            await _context.SaveChangesAsync();

            return MapToDto(item);
        }

        private static TodoItemDto MapToDto(TodoItem item)
        {
            return new TodoItemDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                CreatedAt = item.CreatedAt,
                DueDate = item.DueDate,
                Priority = (int)item.Priority,
                PriorityText = GetPriorityText(item.Priority),
                IsCompleted = item.IsCompleted
            };
        }

        private static string GetPriorityText(Priority priority)
        {
            return priority switch
            {
                Priority.Low => "低",
                Priority.Medium => "中",
                Priority.High => "高",
                _ => ""
            };
        }
    }
}
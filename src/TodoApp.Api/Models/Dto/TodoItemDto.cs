namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// Todoタスクのレスポンス用DTO（PriorityTextフィールドで日本語表示を提供）
    /// </summary>
    public class TodoItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; }
        public string PriorityText { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
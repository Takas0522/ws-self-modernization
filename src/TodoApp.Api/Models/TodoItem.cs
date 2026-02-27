namespace TodoApp.Api.Models
{
    /// <summary>
    /// Todoタスクのエンティティモデル
    /// レガシーの TodoApp.Models.TodoItem と完全互換のプロパティ構成
    /// </summary>
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
        public bool IsCompleted { get; set; } = false;
    }
}
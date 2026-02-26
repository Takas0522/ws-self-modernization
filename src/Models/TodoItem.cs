using System;

namespace TodoApp.Models
{
    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public Priority Priority { get; set; }
        public bool IsCompleted { get; set; }

        public TodoItem()
        {
            CreatedAt = DateTime.Now;
            Priority = Priority.Medium;
            IsCompleted = false;
        }
    }
}

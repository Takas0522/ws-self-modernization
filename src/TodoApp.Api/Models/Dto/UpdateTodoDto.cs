using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// タスク更新用DTO（BR-07: CreatedAt不変, BR-08: IsCompleted不変）
    /// </summary>
    public class UpdateTodoDto
    {
        [Required(ErrorMessage = "タイトルは必須です。")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [Range(0, 2, ErrorMessage = "優先度は0（低）、1（中）、2（高）のいずれかを指定してください。")]
        public int Priority { get; set; } = 1;
    }
}
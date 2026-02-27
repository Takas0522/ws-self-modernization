using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models.Dto
{
    /// <summary>
    /// タスク新規作成用DTO（BR-01: タイトル必須, BR-04: 優先度デフォルトは中）
    /// </summary>
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "タイトルは必須です。")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [Range(0, 2, ErrorMessage = "優先度は0（低）、1（中）、2（高）のいずれかを指定してください。")]
        public int Priority { get; set; } = 1;
    }
}
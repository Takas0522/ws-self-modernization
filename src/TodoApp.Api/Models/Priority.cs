namespace TodoApp.Api.Models
{
    /// <summary>
    /// タスクの優先度を表す列挙型（レガシー互換: Low=0, Medium=1, High=2）
    /// </summary>
    public enum Priority
    {
        /// <summary>低</summary>
        Low = 0,
        /// <summary>中</summary>
        Medium = 1,
        /// <summary>高</summary>
        High = 2
    }
}
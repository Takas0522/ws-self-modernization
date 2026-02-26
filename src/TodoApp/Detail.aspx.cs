using System;
using System.Web.UI;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp
{
    public partial class Detail : Page
    {
        private int _itemId;
        private readonly TodoRepository _repository = new TodoRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            string idParam = Request.QueryString["id"];
            if (string.IsNullOrEmpty(idParam) || !int.TryParse(idParam, out _itemId))
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadItem();
            }
        }

        private void LoadItem()
        {
            var item = _repository.GetById(_itemId);
            if (item == null)
            {
                Response.Redirect("Default.aspx");
                return;
            }

            lblTitle.Text = Server.HtmlEncode(item.Title);
            lblDescription.Text = string.IsNullOrEmpty(item.Description) ? "-" : Server.HtmlEncode(item.Description);
            lblCreatedAt.Text = item.CreatedAt.ToString("yyyy/MM/dd HH:mm");
            lblDueDate.Text = item.DueDate.HasValue ? item.DueDate.Value.ToString("yyyy/MM/dd HH:mm") : "-";

            string priorityText;
            string priorityCss;
            switch (item.Priority)
            {
                case Priority.Low:
                    priorityText = "低";
                    priorityCss = "badge badge-low";
                    break;
                case Priority.High:
                    priorityText = "高";
                    priorityCss = "badge badge-high";
                    break;
                default:
                    priorityText = "中";
                    priorityCss = "badge badge-medium";
                    break;
            }
            lblPriority.Text = priorityText;
            lblPriority.CssClass = priorityCss;

            lblStatus.Text = item.IsCompleted ? "完了" : "未完了";
            btnToggle.Text = item.IsCompleted ? "未完了にする" : "完了にする";
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            Response.Redirect("Edit.aspx?id=" + _itemId);
        }

        protected void btnToggle_Click(object sender, EventArgs e)
        {
            _repository.ToggleComplete(_itemId);
            LoadItem();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            _repository.Delete(_itemId);
            Response.Redirect("Default.aspx");
        }
    }
}

using System;
using System.Web.UI;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp
{
    public partial class Edit : Page
    {
        private int? EditId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                    return id;
                return null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (EditId.HasValue)
                {
                    var repo = new TodoRepository();
                    var item = repo.GetById(EditId.Value);
                    if (item == null)
                    {
                        Response.Redirect("Default.aspx");
                        return;
                    }

                    PageTitle.Text = "タスク編集";
                    Page.Title = "タスク編集";
                    txtTitle.Text = item.Title;
                    txtDescription.Text = item.Description;
                    if (item.DueDate.HasValue)
                    {
                        txtDueDate.Text = item.DueDate.Value.ToString("yyyy-MM-ddTHH:mm");
                    }
                    ddlPriority.SelectedValue = ((int)item.Priority).ToString();
                }
                else
                {
                    PageTitle.Text = "タスク追加";
                    Page.Title = "タスク追加";
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            var repo = new TodoRepository();
            var item = new TodoItem
            {
                Title = txtTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = (Priority)int.Parse(ddlPriority.SelectedValue)
            };

            if (!string.IsNullOrEmpty(txtDueDate.Text))
            {
                DateTime dueDate;
                if (DateTime.TryParse(txtDueDate.Text, out dueDate))
                {
                    item.DueDate = dueDate;
                }
            }

            if (EditId.HasValue)
            {
                item.Id = EditId.Value;
                repo.Update(item);
            }
            else
            {
                repo.Add(item);
            }

            Response.Redirect("Default.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (EditId.HasValue)
            {
                Response.Redirect("Detail.aspx?id=" + EditId.Value);
            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }
    }
}

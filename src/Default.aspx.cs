using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp
{
    public partial class Default : Page
    {
        private TodoRepository _repository = new TodoRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindData();
        }

        protected void rptTodos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ToggleComplete")
            {
                _repository.ToggleComplete(id);
            }
            else if (e.CommandName == "Delete")
            {
                _repository.Delete(id);
            }

            BindData();
        }

        private void BindData()
        {
            string statusFilter = ddlStatusFilter.SelectedValue;
            string priorityFilter = ddlPriorityFilter.SelectedValue;
            string sortField = ddlSortField.SelectedValue;
            string sortDirection = ddlSortDirection.SelectedValue;

            // Use status filter via repository; priority filter applied separately if both are set
            string repoFilter = !string.IsNullOrEmpty(statusFilter) ? statusFilter : priorityFilter;
            var items = _repository.GetAll(sortField, sortDirection, repoFilter);

            // Apply priority filter in memory when both filters are active
            if (!string.IsNullOrEmpty(statusFilter) && !string.IsNullOrEmpty(priorityFilter))
            {
                Priority p;
                switch (priorityFilter)
                {
                    case "low": p = Priority.Low; break;
                    case "medium": p = Priority.Medium; break;
                    case "high": p = Priority.High; break;
                    default: p = Priority.Medium; break;
                }
                items = items.Where(i => i.Priority == p).ToList();
            }

            rptTodos.DataSource = items;
            rptTodos.DataBind();

            pnlEmpty.Visible = items.Count == 0;
            rptTodos.Visible = items.Count > 0;
        }

        protected string GetPriorityText(Priority priority)
        {
            switch (priority)
            {
                case Priority.Low: return "低";
                case Priority.Medium: return "中";
                case Priority.High: return "高";
                default: return "";
            }
        }
    }
}

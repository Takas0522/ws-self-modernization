using System;
using System.Web;
using TodoApp.Data;

namespace TodoApp
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            DatabaseHelper.InitializeDatabase();
        }
    }
}

using System;
using System.Web.UI;

namespace Core.Sites.Maintenance.Services
{
    public partial class Ping : Page
    {
        protected void Page_Load(object sender, EventArgs e) => Response.Write("0");
    }
}
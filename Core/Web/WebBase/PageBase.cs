using Core.Web.Extensions;
using System;
using System.Web.UI;
namespace Core.Web.WebBase
{
    public class PageBase : Page
    {
        protected virtual void InitData() { }

        protected void Page_Load(object sender, EventArgs e) => InitData();
        public T Query<T>(string key, T @default = default) => Request.Query(key, @default);
    }
}
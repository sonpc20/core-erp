using log4net;
using System;
using System.Reflection;
using System.Web.UI;

namespace Core.Sites.Apps.Services
{
    public partial class PageError : Page
    {
        public static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex != null)
            {
                //if (ex is IExceptionMessage || ex is EndException || ex is ValidatorException) return;
                Log.Error(ex);

                // Xử lý thông tin lỗi
                Server.ClearError(); // Xóa lỗi đã được xử lý
            }
        }
    }
}
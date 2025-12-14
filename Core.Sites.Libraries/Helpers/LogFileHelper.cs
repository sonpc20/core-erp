using log4net;
using System.Diagnostics;

namespace Core.Sites.Libraries.Helpers
{
    public class LogFileHelper
    {
        public static ILog Logger
        {
            get
            {
                if (_logger == null)
                {
                    log4net.Config.XmlConfigurator.Configure();
                    _logger = LogManager.GetLogger(new StackTrace().GetFrame(1).GetMethod().DeclaringType);
                }

                return _logger;
            }
        }

        private static ILog _logger;
    }
}
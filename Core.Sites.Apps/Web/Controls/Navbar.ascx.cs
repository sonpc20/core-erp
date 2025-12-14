using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web.Extensions;
using System;
using System.Linq;
using System.Web.UI;

namespace Core.Sites.Apps.Web.Controls
{
    public partial class Navbar : UserControl
    {
        protected Language CurrentLanguage { set; get; }

        protected void Page_Load(object sender, EventArgs e)
        {
            var languages = Language.GetLanguages();
            CurrentLanguage = languages.FirstOrDefault(l => l.LanguageId == PortalContext.Language);
            rpLanguages.DoBind(languages);
        }
    }
}
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System.Collections.Generic;

namespace Core.Sites.Apps.Web.Modules.Common
{
    [Module]
    [Js("/Web/Modules/Common/FormAssignPermission.js")]
    public class FormAssignPermission : PortalModule
    {
        protected override void OnInitData()
        {
            var control = Control<FormAssignPermissionControl>.Create();
            Controls.Add(control);
            OnCreateForm(control);
        }

        protected virtual void OnCreateForm(FormAssignPermissionControl form) { }

        public void Save() => DoSave(this.Query("Pers").SplitTo<int>());
        protected virtual void DoSave(List<int> pers) { }
    }
}
using Core.Business.Entities;
using Core.Settings;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using System.Collections.Generic;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    public class CompanyInput : CompanyInput<CompanyInput>
    {
        public class AlwaysShow : CompanyInput<AlwaysShow>
        {
            public override void StartWithParent() { }
        }
        public class SelectData : SelectDataAttribute
        {
            public SelectData() : base("CompanyId") { }
            public override bool NeedBuildValue => true;
            public override object BuildValue(object value) => PortalContext.CurrentUser.GetCompanyIdAuthen((int)value);

            public class AllowAdmin : SelectData
            {
                public override object BuildValue(object value) => PortalContext.CurrentUser.IsCompanyAdmin ? value : base.BuildValue(value);
            }
        }
    }

    [SelectFireField("CompanyId")]
    public abstract class CompanyInput<T> : SSelectModel<Company, T>, ICompanyInput where T : SSelectModel<Company, T>, ICompanyInput
    {
        protected bool bestUser1      = false; public T BestUser1     (bool bestUser1     ) => Chain(t => t.SetBestUser1(bestUser1));
        protected bool controlEnable  = false; public T ControlEnable (bool controlEnable ) => Chain(t => t.SetControlEnable(controlEnable));
        protected bool showAllCompany = false; public T ShowAllCompany(bool showAllCompany) => Chain(t => t.SetShowAllCompany(showAllCompany));

        public void SetBestUser1                  (bool bestUser1     ) => this.bestUser1      = bestUser1;
        public void SetControlEnable              (bool controlEnable ) => this.controlEnable  = controlEnable;
        public void SetShowAllCompany             (bool showAllCompany) => this.showAllCompany = showAllCompany;
        public T   SetUseDefaultWhenIsCompanyAdmin(                   ) => UseDefault(PortalContext.CurrentUser.IsCompanyAdmin);
        protected override string Module => "ManageCompanies";

        protected override List<Company> GetData()
        {
            var tree = new Company.Tree { };
            if (showAllCompany) return tree.GetInTreeView(0, false);
            else
            {
                var user = bestUser1 && PortalContext.Session.IAccountInfo != null ? PortalContext.Session.IAccountInfo.UserLogin1 : PortalContext.CurrentUser.User;
                //return user.CompanyParentId == 0 && user.CompanyId == BackendSetting.CompanyFullPermission ? 
                //    tree.GetInTreeView(0, false) : 
                //    tree.GetInTreeView(user.CompanyId, true);

                tree.ParentId = user.CompanyParentId == 0 && user.CompanyId == BackendSetting.CompanyFullPermission ? 0 : user.CompanyId;
                return tree.GetInTreeView(tree.ParentId == 0 ? 0 : tree.ParentId, true);
            }
        }

        protected override void OnBeforeRender()
        {
            if (!controlEnable)
                if (_options.ValueIsNull()) Value(PortalContext.CurrentUser.CurrentCompanyId);

            if (bestUser1 && PortalContext.Session.IAccountInfo != null)
            {
                //var config = CompanyConfig.Inst.GetByCompanyId(PortalContext.Session.IAccountInfo.UserLogin1.CompanyId);
                //Form.Show(config.UseBranch);
            }
        }
        public override void StartWithParent() => Form.Show(PortalContext.CurrentUser.CanViewBranchCompany);
    }

    public interface ICompanyInput
    {
        void SetBestUser1     (bool bestUser1);
        void SetControlEnable (bool controlEnable);
        void SetShowAllCompany(bool showAllCompany);
    }
}
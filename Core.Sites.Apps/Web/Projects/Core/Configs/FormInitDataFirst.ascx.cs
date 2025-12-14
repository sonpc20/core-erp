using Core.Extensions;
using Core.Sites.Apps.Web.Controls;
using Core.Sites.Apps.Web.Projects.Core.Accounts.Accounts;
using Core.Sites.Apps.Web.Projects.Core.Accounts.Currencies;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Module]
    [Js("/Web/Projects/Core/Configs/FormInitDataFirst.js")]
    public partial class FormInitDataFirst : PortalModule
    {
        [SetData] public string Title { set; get; } = "Khởi tạo dữ liệu cơ bản";

        private static Dictionary<string, IFormInitDataFirst> Modules { set; get; } = CreateModules().ToDictionary(f => f.GetType().Name);
        private static List<IFormInitDataFirst> CreateModules() => new List<IFormInitDataFirst>
        {
            new ManageCurrencies          { },
            new ManageAccounts            { },
            //new ManageFormulaBuilders     { },
            //new ManageExchangeRates       { },
            //new ManageOrderFroms          { },
            //new ManageOrderStates         { },
            //new ManagePartnerGroups       { },
            //new ManagePartnerSources      { },
            //new ManagePartnerLevels       { },
            //new ManageRegents             { },
            //new ManageVisaTypes           { },
            //new ManageVisaVisitPurposes   { },
            //new ManageServices            { },
            ////new ManageServiceClasses    { },

            //new ManageTourTypes           { },
            //new ManageTourLevels          { },
            //new ManageShifts              { },
            //new ManageApprovalFlows       { },

            //new ManageInteractionStatuses { },
            //new ManageInteractionTypes    { },
        };

        IEnumerable<KeyValuePair<string, IFormInitDataFirst>> modules = null;

        protected override void OnInitData()
        {
            modules = Modules.Where(m => m.Value.CanCopy).ToList();
            //rpModules1.DoBind(modules.Take(9));
            //rpModules2.DoBind(modules.Skip(9).Take(9));
        }
        public void Copy(string module)
        {
            var rModule = Modules.TryGet(module);
            if (rModule == null || !rModule.CanCopy) return;
            rModule.Copy();
        }

        protected void BoundCol1(FCol col, object data) => col.ContentOfContainer.Find<ShRepeater>("rpModules1").DoBind(modules.Take(9));
        protected void BoundCol2(FCol col, object data) => col.ContentOfContainer.Find<ShRepeater>("rpModules2").DoBind(modules.Skip(9).Take(9));
    }

    public interface IFormInitDataFirst
    {
        string Title { get; }
        string Icon  { get; }

        bool CanCopy { get; }
        bool NotYet  { get; }
        void Copy();
    }
}
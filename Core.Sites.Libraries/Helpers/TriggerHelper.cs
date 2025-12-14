using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Workers;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business.CompanyCenter;
using System.Linq;

namespace Core.Sites.Libraries.Helpers
{
    public class TriggerHelper<TContext, TTrigger, TBarrel>
        where TTrigger : Trigger<TTrigger>, new()
        where TContext : FireTrigger.Context<TTrigger>, new()
        where TBarrel  : FireTrigger.Barrel<TContext, TTrigger>, new()
    {
        public static void RunAgain(int companyId)
        {
            var company = new Company { CompanyId = companyId }.GetOneByKey();
            var setting = new CompanySettingInWorker
            {
                Company         = company,
                GetPers         = () => CompanyHelper.GetListPermissionOfCompany(companyId),
                ConfigByCompany = Company.Config.Inst.GetByCompanyId(companyId),
                //ConfigByAdmin   = CompanyConfig.Inst.GetByCompanyId(companyId)
            };

            var items = new Trigger<TTrigger>.Query { CompanyId = companyId }.GetList();
            var barrel = new TBarrel { };

            ShTransaction.Do<MainDb.Service>(service => 
            {
                barrel.Processes.ForEach(p => p.DeleteData(companyId, service));

                items.ForEach(item =>
                {
                    using (var context = new TContext { ET = item, Service = service, Setting = setting })
                    {
                        context.Init();
                        barrel.Processes.Where(p => p.CanRun(context)).ForEach(p => p.Work(context, service));
                    }
                });
            });
        }
    }
}
using Core.Business.Entities;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.Web.WebBase.HtmlBuilders;

namespace Core.Sites.Libraries.SControls
{
    public abstract class SSelectInput<T, TChain> : SSelectModel<T, TChain>
        where TChain : SSelectModel<T, TChain>
        where T : ModelBase, new()
    {
        public class SourceForCompany<TDataSource> : Source<TDataSource>, ISSelectCompany where TDataSource : Query<T>, ICompanyValidate, new()
        {
            [SelectData("CompanyId")] protected int companyId { set => Query.CompanyId = value; get => Query.CompanyId; }
            public TChain CompanyId(int companyId) => Chain(t => this.companyId = companyId);
            void ISSelectCompany.CompanyId(int companyId) => this.companyId = companyId;
        }
    }
}
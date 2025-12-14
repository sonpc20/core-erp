using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Enums;
using Core.Business.Identitier.Users;
using Core.Business.Services.Templates;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Reflectors;
using Core.Settings;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Apps.Web.Projects.Core.Companies
{
    public partial class ManageCompanies_FormEdit : FormEdit<Company, ManageCompanies_FormEdit.DataSave>
    {
        public class DataSave : DataSaveBase
        {
            //public CompanyConfig               CompanyConfig               { set; get; }
            public User                        User                        { set; get; }
            public Email                       WelcomeMail                 { set; get; }

            public Company.Config.ConfigData   ConfigOfCompanyCreator      { set; get; }

            public List<Company>               Childs                      { set; get; }
            public Company                     Parent                      { set; get; }
            public List<Company>               ChildsOfParent              { set; get; }

            public bool                        NeedSaveChildsDisable       { set; get; }
            public bool                        NeedSaveSubDomain           { set; get; }

            public CompanyPackageService       CompanyPackageService       { set; get; }
            public CompanyPackageServiceDetail CompanyPackageServiceDetail { set; get; }
        }

        private ProcessBase process = null;
        protected ProcessBase Process
        {
            get
            {
                if (process == null)
                {
                    process      = PortalContext.CurrentUser.CurrentCompanyId == BackendSetting.CompanyFullPermission ? (ProcessBase)new ProcessBase.ByCompanyAdmin { } : new ProcessBase.ByCompanyCustomer { };
                    process.Form = this;
                }
                return process;
            }
        }

        #region Khi bấm thêm mới hoặc edit
        protected override void CreateNew(Company t) => Process.GetDefaultWhenNew(t);
        protected override void WhenEdit()
        {
            if (Entity.CompanyId == PortalContext.CurrentUser.CurrentCompanyId && !PortalContext.CurrentUser.IsCompanyAdmin) throw new Error(Const.CORE_32);
            if (Entity.ParentCompanyId > 0)
            {
                var parent = new Company { CompanyId = Entity.ParentCompanyId }.GetOneByKey();
                Entity.DomainUsed = parent.DomainUsed;
                Entity.SubDomain = parent.SubDomain;
            }
        }
        #endregion

        #region lưu
        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave data)
        {
            if (Entity.SubDomain.IsNotNull()) Entity.SubDomain = Entity.SubDomain.ToLower();
            Entity.UserLock = (data.Old == null || (data.Old != null && !data.Old.IsLock)) && Entity.IsLock ? PortalContext.CurrentUser.User.UserId : 0;

            Process.FillDataSave(data);
            Process.Validate(data);
        }
        protected override void OnAfterSave(DataSave data) => Process.Save(data);
        #endregion

        public abstract class ProcessBase
        {
            public ManageCompanies_FormEdit Form      { set; get; }
            protected abstract int          CompanyId {      get; }
            protected abstract int GetParentCompanyIdWhenNew(Company t);

            public void GetDefaultWhenNew(Company t) => Form.Entity.ParentCompanyId = GetParentCompanyIdWhenNew(t);
            public void FillDataSave(DataSave data)
            {
                if (data.Old == null)
                {
                    //FillNewCompanyConfig(data);
                    Form.Entity.ParentCompanyId = GetParentCompanyIdWhenNew(Form.Entity);

                    if (Form.Entity.ParentCompanyId == 0) data.User = new User
                    {
                        CreatedBy   = PortalContext.CurrentUser.User.UserId,
                        CreatedDate = Stw.DateNow,
                        UserName    = "manager",
                        IsAdmin     = true,
                        FullName    = "Quản trị viên",
                        Password    = StringExtension.CreateRandomPasswordWithRandomLength(8, 10),
                        SubDomain   = Form.Entity.SubDomain,
                        Email       = Form.Entity.Email,
                        Mobile      = Form.Entity.Phone,
                        Gender      = Gender.Male,
                        Address     = Form.Entity.Address,
                        IsUser      = true
                    };

                    data.ConfigOfCompanyCreator = Company.Config.New.InService(data.Service).GetConfigData(Form.Entity.ParentCompanyId == 0 ? CompanyId : Form.Entity.ParentCompanyId);
                    if (data.ConfigOfCompanyCreator.T1.EmailWelcome.Subject.IsNotNull() && data.ConfigOfCompanyCreator.T1.EmailWelcome.Body.IsNotNull())
                    {
                        data.WelcomeMail = new Email { CreatedDate = Stw.DateNow, CreatedByUserId = PortalContext.CurrentUser.User.UserId };
                        var emailData    = new UserEmailPassword
                        {
                            FullName = data.User.FullName,
                            UserName = $"{data.User.UserName}@{data.User.SubDomain}",
                            Password = data.User.Password,
                            LoginUrl = PortalContext.DomainFull
                        };
                        data.WelcomeMail.ToEmail   = Form.Entity.Email;
                        data.WelcomeMail.Subject   = data.ConfigOfCompanyCreator.T1.EmailWelcome.Subject;
                        data.WelcomeMail.Body      = data.ConfigOfCompanyCreator.T1.EmailWelcome.Body; //TemplateHelper.RunCompile(dataSave.ConfigOfCompanyCreator.T1.EmailWelcomeTemplate, emailData);
                        data.WelcomeMail.CompanyId = data.ConfigOfCompanyCreator.T1.CompanyId;
                        data.WelcomeMail.Format(emailData);
                    }
                }

                else
                {
                    //data.CompanyConfig = CompanyConfig.New.InService(data.Service).GetByCompanyId(Form.Entity.CompanyId);

                    //if (data.CompanyConfig == null) FillNewCompanyConfig(data);
                    //else data.CompanyConfig = null;

                    data.Childs = new Company.DataSource { ParentId = Form.Entity.CompanyId, Service = data.Service }.GetList();
                }

                if (Form.Entity.ParentCompanyId != 0)
                {
                    data.Parent         = new Company { CompanyId = Form.Entity.ParentCompanyId }.InService(data.Service).GetOneByKey();
                    data.ChildsOfParent = new Company.DataSource { ParentId = data.Parent.CompanyId, Service = data.Service }.GetList();
                }

                // Lấy gói dịch vụ cho công ty được thêm mới
                if (data.Old == null)
                {
                    if (data.Parent != null)
                        data.CompanyPackageService = new CompanyPackageService.Query { CompanyId = data.Parent.CompanyId, Service = data.Service }.GetFirst();

                    if (data.CompanyPackageService == null)
                    {
                        data.CompanyPackageService       = new CompanyPackageService       { PackageServiceIds = PortalContext.GlobalConfig.Config.PackageServiceIdDefault.ToString(), StartTime = Stw.DateNow, TimeUpdated = Stw.DateNow, ApplyConfigToCompany = true };
                        data.CompanyPackageServiceDetail = new CompanyPackageServiceDetail { PackageServiceId  = PortalContext.GlobalConfig.Config.PackageServiceIdDefault };
                    }
                }

                if (data.Parent != null)
                {
                    Form.Entity.SubDomain    = data.Parent.SubDomain;
                    Form.Entity.DomainUsed   = data.Parent.DomainUsed;
                    Form.Entity.ParentRootId = data.Parent.ParentRootId;
                }
            }
            //protected CompanyConfig CompanyConfigWhenNew(DataSave data) => CompanyConfig.New.InService(data.Service).GetByCompanyId(CompanyId);
            //private void FillNewCompanyConfig(DataSave data)
            //{
            //    data.CompanyConfig          = CompanyConfigWhenNew(data);
            //    data.CompanyConfig.ConfigId = 0;
            //}
            public void Save(DataSave data)
            {
                data.WelcomeMail?.InService(data.Service).Insert();

                if (data.User != null)
                {
                    data.User.CompanyId    = Form.Entity.CompanyId;
                    data.User.EmployeeCode = new EmployeeIdentity { CompanyId = Form.Entity.CompanyId, Service = data.Service }.GetCodeAndIncerment(); // Fix lỗi tạo công ty thì tạo nhân viên employee mã nhân viên đầu tiên
                    data.User.Password     = data.User.Password.EncryptPassword();
                    data.User.InService(data.Service).Insert();
                }
                //if (data.CompanyConfig != null)
                //{
                //    data.CompanyConfig.CompanyId = Form.Entity.CompanyId;
                //    data.CompanyConfig.InService(data.Service).Insert();
                //}
                if (data.ConfigOfCompanyCreator != null) // Lần đầu thêm mới công ty sẽ sao chép 1 phần cấu hình có thể copy được từ công ty cha
                {
                    var configOfCompany = new Company.Config { CompanyId = Form.Entity.CompanyId }.InService(data.Service);

                    ReflectTypeListPropertyWithAttribute<Company.Config.ConfigCanCopyAttribute>.Inst[typeof(Company.Config.Item)].SJoin(data.ConfigOfCompanyCreator.T3, p => p.T1.Name, c => c.KeyConfig, (p, c) =>
                    {
                        configOfCompany.KeyConfig = c.KeyConfig;
                        configOfCompany.Value     = c.Value;
                        configOfCompany.UpdateConfig();
                    });
                }
                if (data.Childs != null)
                {
                    if (data.NeedSaveChildsDisable) data.Childs.ForEach(c => new User.Query { CompanyId = c.CompanyId }.Set(f => f.IsLock, true).Exe(data.Service));

                    data.Childs.ForEach(c =>
                    {
                        var updater = new User.Query { CompanyId = c.CompanyId }.GetUpdater();
                        if (data.NeedSaveChildsDisable) updater.Set(f => f.IsLock, true);
                        updater.Exe(data.Service);

                        if (data.NeedSaveSubDomain)
                            c.Set(f => f.SubDomain, Form.Entity.SubDomain).Update(data.Service);
                    });

                    //if (dataSave.NeedSaveExpireDate)
                    //    new Company.DataSource { ParentId = t.ParentCompanyId }.Where($"e.ExpireDate > '{t.ExpireDate:yyyy-MM-dd HH:mm:ss}'").Set(f => f.ExpireDate, t.ExpireDate).Exe(service);
                }
                if (data.CompanyPackageService != null)
                {
                    data.CompanyPackageService.Id = 0;
                    data.CompanyPackageService.CompanyId = Form.Entity.CompanyId;
                    data.CompanyPackageService.InService(data.Service).Insert();

                    data.CompanyPackageServiceDetail.CompanyPackageServiceId = data.CompanyPackageService.Id;
                    data.CompanyPackageServiceDetail.InService(data.Service).Insert();
                }
                if (data.Old == null && Form.Entity.ParentCompanyId == 0)
                    Form.Entity.Set(f => f.ParentRootId, Form.Entity.CompanyId).Update(data.Service);
            }
            public void Validate(DataSave data)
            {
                if (Form.Entity.ParentCompanyId == 0) Form.Entity.InService(data.Service).ThrowIfExists(c => c.CompanyId, c => c.SubDomain); // Chỉ validate trung SubDomain với những công ty cha
                new Company.Tree { Service = data.Service }.ThrownIfParentNotValid(Form.Entity);

                if (data.Childs != null)
                {
                    var childs0 = data.Childs.Where(c => c.ParentCompanyId == Form.Entity.CompanyId).ToList();
                    data.NeedSaveChildsDisable = Form.Entity.MaxUser < childs0.Sum(c => c.MaxUser);    // Tổng MaxUser công ty con mà lớn cha thì nghĩa là đang update số lượng user đăng ký ít đi
                    // dataSave.NeedSaveExpireDate = Provider.OldEntity.ExpireDate != t.ExpireDate; // Nếu có sự thay đổi ngày hêt hạn => sẽ update lại những công ty ngày hết hạn phải không vượt quá ngày hết hạn của cha                                        
                    data.NeedSaveSubDomain = data.Parent == null && data.Old != null && data.Old.SubDomain != Form.Entity.SubDomain; // Nếu công ty cha trên cùng thay đổi domain thì các công ty con cũng phải thay đổi domain theo
                }
                if (data.Parent != null)
                {
                    if (Form.Entity.ExpireDate > data.Parent.ExpireDate)
                        throw new ErrorMessageException($"Không thể nhập ngày hết hạn sử dụng lớn hơn {data.Parent.ExpireDate:dd/MM/yyyyy}");

                    var childsButNotCurrentEdit = data.ChildsOfParent.Where(c => c.ParentCompanyId == data.Parent.CompanyId && c.CompanyId != Form.Entity.CompanyId).ToList();
                    var totalMaxUserOfChildButNotCurrentEdit = childsButNotCurrentEdit.Sum(c => c.MaxUser);

                    var totalMaxUserCanSave = data.Parent.MaxUser.Value - totalMaxUserOfChildButNotCurrentEdit;

                    if (Form.Entity.MaxUser > totalMaxUserCanSave)
                        throw new ErrorMessageException("Không thể nhập số lượng tổng người dùng vượt quá {0}", totalMaxUserCanSave);
                }

                if (Form.Entity.CompanyId > 0) PortalContext.CurrentUser.ThrowIfCompanyIdNotValidWithUserCurrent(Form.Entity.CompanyId, string.Empty);
                if (Form.Entity.ParentCompanyId > 0) PortalContext.CurrentUser.ThrowIfCompanyIdNotValidWithUserCurrent(Form.Entity.ParentCompanyId, "Công ty cha không phù hợp với công ty của người dùng hiện tại");

            }
            public class ByCompanyAdmin : ProcessBase
            {
                protected override int CompanyId => BackendSetting.CompanyFullPermission;
                protected override int GetParentCompanyIdWhenNew(Company t) => t.ParentCompanyId > 0 ? t.ParentCompanyId : 0;
            }
            public class ByCompanyCustomer : ProcessBase
            {
                protected override int CompanyId => PortalContext.CurrentUser.CurrentCompanyId;
                protected override int GetParentCompanyIdWhenNew(Company t) => t.ParentCompanyId > 0 ? t.ParentCompanyId : CompanyId;
            }
        }
    }
}
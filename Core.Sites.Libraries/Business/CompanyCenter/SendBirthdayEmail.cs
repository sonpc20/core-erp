using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Services.Templates;
using Core.Extensions;
namespace Core.Sites.Libraries.Business.CompanyCenter
{
    public class SendBirthdayEmail : SendBirthday
    {
        public Email Email { private set; get; }

        public override void Build()
        {
            if (Center.Info.Email.IsNull()) return;

            Email = new Email
            {
                CompanyId    = Center.Item.CompanyId,
                ToEmail      = Center.Info.Email,
                CreatedDate  = Stw.DateNow,
                DateNeedSend = Stw.DateNow
            };

            switch (Center.Info.ObjectType)
            {
                case ObjectType.Employee:
                    //Email.Subject = Center.Setting.ConfigByCompany.EmailBirthdayOfEmployeeSubject;
                    //Email.Body    = Center.Setting.ConfigByCompany.EmailBirthdayOfEmployeeTemplate;
                    break;
            }

            Email.Format(Center.InfoData);
        }

        public override bool Can() => Email.IsNotNull();

        public override void Send()
        {
            Email.InService(Center.Service).Insert();
        }
    }
}
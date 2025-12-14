using Core.Attributes;
using Core.Business.Entities.Send.Enum;
using Core.Extensions;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    public partial class Company
    {
        public partial class Config
        {
            public partial class Item
            {
                [ConfigCanCopy, Config            (              "EmailHost",                                                      Tab = Tab.Email)                    ] public string    EmailHost                              { set; get; }
                [ConfigCanCopy, Config            (              "Tên người gửi",                                                  Tab = Tab.Email)                    ] public string    EmailSendBy                            { set; get; }
                [ConfigCanCopy, Config            (              "Email Port",                                                     Tab = Tab.Email)                    ] public int?      EmailPort                              { set; get; }
                [ConfigCanCopy, Config            (              "Tài khoản email gửi",                                            Tab = Tab.Email)                    ] public string    EmailFromId                            { set; get; }
                [ConfigCanCopy, Config            (              "Mật khẩu email gửi",                                             Tab = Tab.Email)                    ] public string    EmailFromPassword                      { set; get; }
                [ConfigCanCopy, Config            (              "Email CC",                                                       Tab = Tab.Email)                    ] public string    EmailCC                                { set; get; }

                //[ConfigCanCopy, Config(Name = "Email Reset Password Subject", Tab = Tab.Email)] public string EmailResetPasswordSubject { set; get; }
                //[ConfigCanCopy, ConfigInputHtml(Name = "Email Reset Password Template", UseOnlyPopup = true, Tab = Tab.Email)] public string EmailResetPasswordTemplate { set; get; }

                private Email emailWelcome = null;
                [JsonIgnore] public Email EmailWelcome
                {
                    get
                    {
                        if (emailWelcome == null) emailWelcome = EmailWelcomeJson.JsonToObject<Email>() ?? new Email { };
                        return emailWelcome;
                    }
                }
                [ConfigCanCopy, ConfigEmail("Email chào đón nhân viên mới", typeof(UserEmailPassword), Tab = Tab.Email)] public string EmailWelcomeJson { set; get; }

                //[Config(Name = "SendGrid Api",                                                                                                              Tab = Tab.Email)]                      
                public string SendGrid_API { set; get; }
                //[Config(Name = "SendGrid Api Email",                                                                                                        Tab = Tab.Email)]                      
                public string SendGrid_API_Email { set; get; }
                //[Config(Name = "SendGrid API Name",                                                                                                         Tab = Tab.Email)]                      
                public string SendGrid_API_Name { set; get; }

                //[Config(Name = "Công cụ gửi email",                                                                                                         Tab = Tab.Email)]
                public EmailProvider EmailProvider { set; get; } = EmailProvider.Gmail;
            }

            public class Email
            {
                [PropertyInfo("Tiêu đề")]  public string Subject { set; get; }
                [PropertyInfo("Nội dung")] public string Body    { set; get; }
            }
        }
    }
}
using Core.Attributes;
using Core.Extensions;
using Core.Utility;

namespace Core.Business.Entities.Send.Enum
{
    public enum EmailProvider : byte
    {
        [FieldInfo(Name = "-- Chọn công cụ mail --")] Unknown = 0,
        [GmailProvider(Name = "Gmail")] Gmail = 1,
        //[SendGridProvider(Name = "SendGrid")] SendGrid = 2
    }

    public abstract class EmailProviderAttribute : FieldInfoAttribute
    {
        public abstract IEmailProvider GetEmailProvider(Company.Config.Item config);
    }

    public class GmailProviderAttribute : EmailProviderAttribute
    {
        public override IEmailProvider GetEmailProvider(Company.Config.Item config) => new GmailProvider { ShMailer = GetShMailer(config) };
        public static ShMailer GetShMailer(Company.Config.Item config)
        {
            var mailer = new ShMailer();
            mailer.Smtp.Host = config.EmailHost.WhenEmpty("smtp.gmail.com");
            
            if (config.EmailSendBy      .IsNotNull()) mailer.SendBy            = config.EmailSendBy;

            if (config.EmailPort        .IsNotNull()) mailer.Smtp.Port         = config.EmailPort.Value;
            if (config.EmailCC          .IsNotNull()) mailer.Mail.CC.Add(config.EmailCC);

            if (config.EmailFromId      .IsNotNull()) mailer.EmailFrom         = config.EmailFromId;
            if (config.EmailFromPassword.IsNotNull()) mailer.PasswordEmailFrom = config.EmailFromPassword;
            return mailer;
        }
    }
    //public class SendGridProviderAttribute : EmailProviderAttribute
    //{
    //    public override IEmailProvider GetEmailProvider(Company.Config.Item config)
    //    {
    //        var sendGridClient = new SendGridClient(config.SendGrid_API);
    //        var sgp = new SendGridProvider { SendGridClient = sendGridClient };
    //        sgp.SendGridMessage.SetFrom(config.SendGrid_API_Email, config.SendGrid_API_Name);            
    //        return sgp;
    //    }
    //}
    public static class EmailProviderExtension
    {
        public static IEmailProvider GetEmailProvider(this EmailProvider email, Company.Config.Item config)
        {
            if (email == EmailProvider.Unknown) return null;
            return EnumHelper<EmailProvider, EmailProviderAttribute>.Inst.GetAttribute(email).GetEmailProvider(config);
        }
    }
}
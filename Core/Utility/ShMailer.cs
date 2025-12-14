using Core.Extensions;
using Core.Utility.Spiders;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
namespace Core.Utility
{
    public class ShMailer
    {
        #region Properties
        public SmtpClient  Smtp              { set; get; } = new SmtpClient();
        public MailMessage Mail              { set; get; } = new MailMessage();
        public string      EmailFrom         { set; get; } = "xxxx@gmail.com";
        public string      PasswordEmailFrom { set; get; } = "xxxx";
        public string      SendBy            { set; get; } = "xxxxx";
        #endregion

        public bool Send(string domainResource, Action<Exception> aex = null)
        {
            try
            {
                if(domainResource.IsNotNull()) Mail.Body = FormatBody(domainResource, Mail.Body);

                Smtp.EnableSsl = true;
                // pro20.emailserver.vn
                // 465

                //Smtp.EnableSsl = false;
                //this.Smtp.Host =  "smtp.gmail.com";
                // https://myaccount.google.com/u/2/lesssecureapps?pageId=none&pli=1
                // https://myaccount.google.com/apppasswords

                // this.Smtp.UseDefaultCredentials = false;
                Smtp.Credentials = new NetworkCredential(EmailFrom, PasswordEmailFrom);

                Mail.From         = new MailAddress(EmailFrom, SendBy);
                Mail.BodyEncoding = Mail.SubjectEncoding = Encoding.UTF8;
                Mail.IsBodyHtml   = true;
                Mail.Priority     = MailPriority.High;
                Smtp.Send(Mail);
                return true;
            }
            catch(Exception ex)
            {
                aex?.Invoke(ex);
                return false;
            }
        }

        public static string FormatBody(string domainResource, string body)
        {
            if (domainResource.IsNull()) return string.Empty;
            
            var spider = new Spider { Html = body };
            spider.Find("img").ForEach(img =>
            {
                var src = img.Attributes["src"].Value;
                if (src.IndexOf("http://") < 0)
                    img.Attributes["src"].Value = domainResource + src; //AppSettings.RootPath + src;
            });
            spider.Find("a").ForEach(a =>
            {
                var src = a.Attributes["href"].Value;
                if (src.IndexOf("http://") < 0 && src.IndexOf("https://") < 0)
                    a.Attributes["href"].Value = domainResource + src; //AppSettings.RootPath + src;
            });
            return spider.Html;
        }
    }
    public interface IMailerInfo
    {
        string EmailHost         { get; }
        string EmailSendBy       { get; }
        int    EmailPort         { get; }
        string EmailCC           { get; }
        string EmailFromId       { get; }
        string EmailFromPassword { get; }
    }

    public interface IMsgContent
    {
        string Subject { set; get; }
        string Body    { set; get; }
    }

    public interface IEmailProvider : IMsgContent
    {

        void ToEmail(string emails);
        void ToEmail(params EmailTo[] emails);
        bool Send(string domain, Action<Exception> aex);
    }
    public class EmailTo
    {
        public string Email { set; get; }
        public string Name  { set; get; }
    }
    public class GmailProvider : IEmailProvider
    {
        public ShMailer ShMailer { set; get; }
        public string   Subject  { set => ShMailer.Mail.Subject = value; get => ShMailer.Mail.Subject; }
        public string   Body     { set => ShMailer.Mail.Body    = value; get => ShMailer.Mail.Body;    }

        public void ToEmail(string emails)                     => ShMailer.Mail.To.Add(emails);
        public bool Send(string domain, Action<Exception> aex) => ShMailer.Send(domain, aex);
        public void ToEmail(params EmailTo[] emails)           => ShMailer.Mail.To.Add(emails.JoinString(e => e.Email));
    }

    //public class SendGridProvider : IEmailProvider
    //{
    //    public SendGridClient SendGridClient { set; get; }
    //    public SendGridMessage SendGridMessage { set; get; } = new SendGridMessage();

    //    public string Subject { set => SendGridMessage.SetSubject(value); }
    //    public string Body { set; get; } //{ set => SendGridMessage.AddContent(MimeType.Html, value); }
    //    public bool Send(string domain, Action<Exception> aex)
    //    {
    //        try
    //        {
    //            if (domain.IsNotNull())
    //            {
    //                var spider = new Spider { Html = Body };
    //                spider.Find("img").ForEach(img =>
    //                {
    //                    var src = img.Attributes["src"].Value;
    //                    if (src.IndexOf("http://") < 0)
    //                        img.Attributes["src"].Value = domain + src; //AppSettings.RootPath + src;
    //                });

    //                spider.Find("a").ForEach(a =>
    //                {
    //                    var src = a.Attributes["href"].Value;
    //                    if (src.IndexOf("http://") < 0 && src.IndexOf("https://") < 0)
    //                        a.Attributes["href"].Value = domain + src; //AppSettings.RootPath + src;
    //                });

    //                Body = spider.Html;
    //            }
    //            SendGridMessage.AddContent(MimeType.Html, Body);
    //            var response = SendHelper().Result;
    //            return response.StatusCode == HttpStatusCode.Accepted;
    //        }
    //        catch(Exception ex)
    //        {
    //            aex?.Invoke(ex);
    //            return false;
    //        }
    //    }
    //    protected async Task<Response> SendHelper() => await SendGridClient.SendEmailAsync(SendGridMessage);
    //    public void ToEmail(string emails) => SendGridMessage.AddTo(emails);
    //    public void ToEmail(params EmailTo[] emails) => emails.ForEach(e => SendGridMessage.AddTo(e.Email, e.Name));
    //}
}

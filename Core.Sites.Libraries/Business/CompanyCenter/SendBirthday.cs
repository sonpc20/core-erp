using Core.DataBase.ADOProvider;
namespace Core.Sites.Libraries.Business.CompanyCenter
{
    public class SendBirthday
    {
        public SendBirthdayCenter Center { set; get; }

        public virtual bool Can  () => false;
        public virtual void Build() { }
        public virtual void Send () { }
    }
}
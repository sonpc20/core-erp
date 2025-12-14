using Core.Business.Entities;
using Core.Business.Entities.Workers;
using Core.DataBase.ADOProvider;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Business.CompanyCenter
{
    public class SendBirthdayCenter
    {
        public IForBirthday           Info     {         set; get; } // Thông tin gốc của người, đối tác cần được gửi chúc mừng.
        public BirthdayInfo           InfoData { private set; get; } // Chứa thông tin để được Format theo các Template
        public LogDateCompany         Item     {         set; get; }
        public CompanySettingInWorker Setting  {         set; get; }

        public IDataBaseService       Service  {         set; get; }


        public void Send()
        {
            InfoData = new BirthdayInfo { Birthday = DateTime.Today, CompanyName = Info.CompanyNameOfPartner, FullName = Info.FullName, Code = Info.Code };

            var sendBirthdays = new List<SendBirthday>
            {
                new SendBirthdayEmail { Center = this },
            };

            sendBirthdays.ForEach(sb => sb.Build());
            if (!sendBirthdays.Any(sb => sb.Can())) return;

            sendBirthdays.ForEach(sb => sb.Send());
        }
    }
}
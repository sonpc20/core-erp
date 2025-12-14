using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;

namespace Core.Utility.GoogleApi
{
    public class FireBase
    {
        public string CredentiaJson { set; get; }
        public string AppId { private set; get; } = $"{Singleton<Random>.Inst.Next(99999)}.{Singleton<Random>.Inst.Next(99999)}";
        protected FirebaseApp FirebaseApp { private set; get; }

        public void Start() => FirebaseApp = FirebaseApp.Create(new AppOptions { Credential = GoogleCredential.FromJson(CredentiaJson) }, AppId);

        public void ReStart()
        {
            AppId = $"{Singleton<Random>.Inst.Next(99999)}.{Singleton<Random>.Inst.Next(99999)}";
            Start();
        }

        public Result Send(string token, string title, string content, Dictionary<string, string> data)
        {
            var result = new Result { };
            try
            {
                var message = new Message()
                {
                    Token = token,
                    Notification = new Notification { Title = title, Body = content },
                    Data = data
                };
                result.Response = FirebaseMessaging.GetMessaging(FirebaseApp).SendAsync(message).Result;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Ok = false;
            }
            return result;
        }

        public class Result
        {
            public bool Ok { set; get; } = true;
            public Exception Exception { set; get; }
            public string Response { set; get; }
        }
    }
}
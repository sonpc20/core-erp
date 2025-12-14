using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using RestSharp.Authenticators.OAuth2;
using RestSharp.Serializers.NewtonsoftJson;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;

namespace Core.Web.Api
{
    public class RestApiDriver
    {
        private string baseUrl = string.Empty;
        public string BaseUrl
        {
            set => baseUrl = value;
            get => baseUrl;
        }

        private RestClient CreateClient()
        {
            var client = new RestClient(baseUrl);
            client.UseNewtonsoftJson();
            OnCreateClient(client);
            return client;
        }

        protected virtual void OnCreateClient(RestClient client) { }

        protected virtual bool ValidateRequest(Request request) => true;

        protected Response<TResponse> Execute<TRequest, TResponse>(TRequest request) where TRequest : Request where TResponse : IResponse, new()
        {
            if (!ValidateRequest(request)) return default;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var client = CreateClient())
            {
                var rq = new RestRequest(request.Url, request.Method);
                request.Format(rq);
                request.Format(client);

                if (request is IRequestBasicAuthentication) client.Authenticator = new HttpBasicAuthenticator(request.As<IRequestBasicAuthentication>().ClientId, request.As<IRequestBasicAuthentication>().ClientSercret);
                if (request is IRequestBearerAuthorization) client.Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(request.As<IRequestBearerAuthorization>().AccessToken, "Bearer");
                                
                var rs = client.Execute(rq);
                var response = new Response<TResponse> { };

                if (rs.StatusCode == HttpStatusCode.OK || rs.Content.IsNotNull())
                {
                    try { response.Data = rs.Content.JsonToObject<TResponse>(); }
                    catch (Exception ex)
                    {
                        response.Message = rs.Content.JsonToObject<ResponseMessage>();
                        if (response.Message == null)
                        {
                            response.Message = new ResponseMessage
                            {
                                Error = new ResponseMessageError
                                {
                                    Message = ex.StackTrace,
                                    Code    = ex.Message
                                }
                            };
                        }
                        response.Data = new TResponse
                        {
                            Message = response.Message.Error.Message
                        };
                    }
                }
                
                return response;
            }
        }

        public abstract class Request
        {
            public abstract string Url    { get; }
            public virtual Method  Method { get; } = Method.Post;

            protected List<Pair<PropertyInfo, ParameterAttribute>> Parameters => ReflectTypeListPropertyWithAttribute<ParameterAttribute>.Inst[GetType()];
            protected List<Pair<PropertyInfo, HeaderAttribute>>    Headers    => ReflectTypeListPropertyWithAttribute<HeaderAttribute>   .Inst[GetType()];
            protected List<Pair<PropertyInfo, SegmentAttribute>>   Segments   => ReflectTypeListPropertyWithAttribute<SegmentAttribute>  .Inst[GetType()];

            public void Format(RestRequest rq)
            {
                Headers .ForEach(h => rq.AddHeader    (h.T2.Name.IsNull() ? h.T1.Name : h.T2.Name, Convert.ToString(h.T1.GetValue(this))));
                Segments.ForEach(h => rq.AddUrlSegment(h.T2.Name.IsNull() ? h.T1.Name : h.T2.Name, Convert.ToString(h.T1.GetValue(this))));

                OnBeforeFormatRequest(rq);
                FormatRequest(rq);
                OnAfterFormatRequest(rq);
            }
            public virtual void Format(RestClient client) { }

            protected virtual void OnBeforeFormatRequest(RestRequest rq) { }
            protected virtual void FormatRequest        (RestRequest rq) { }
            protected virtual void OnAfterFormatRequest (RestRequest rq) { }

            public abstract class FormData : Request
            {
                protected override void FormatRequest(RestRequest rq) => Parameters.ForEach(p => p.T2.Add(rq, p.T1, this));

                public abstract class X_WWW_UrlEncoded : FormData
                {
                    protected override void OnBeforeFormatRequest(RestRequest rq) => rq.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                }

                public abstract class Multipart : FormData
                {
                    // protected override void OnBeforeFormatRequest(RestRequest rq) => rq.AddHeader("Content-Type", "form-data/multipart");
                }
            }
            public abstract class Raw : Request
            {
                protected abstract string ContentType { get; }

                protected override void OnBeforeFormatRequest(RestRequest rq) => rq.AddHeader("Content-Type", ContentType);
                protected override void FormatRequest        (RestRequest rq) => rq.AddParameter(ContentType, GetValue(), ParameterType.RequestBody);
                protected abstract string GetValue();

                public abstract class Text : Raw
                {
                    protected override string ContentType => "text/plain";
                    protected override string GetValue()  => Parameters.JoinString(p => p.T2.BuildQuery(p.T1, this), "&");
                }
                public abstract class Json : Raw
                {
                    protected override string ContentType => "application/json";
                    protected override string GetValue()  => this.ToJson2();
                }
            }
        }

        public class ParameterAttribute : Attribute
        {
            public string Name { set; get; }
            public virtual void Add(RestRequest rq, PropertyInfo pi, Request request) => rq.AddParameter(Name.IsNull() ? pi.Name : Name, Convert.ToString(pi.GetValue(request)));
            public string BuildQuery(PropertyInfo pi, Request request) => $"{(Name.IsNull() ? pi.Name : Name)}={pi.GetValue(request)}";
        }
        public class FileAttribute : ParameterAttribute
        {
            public override void Add(RestRequest rq, PropertyInfo pi, Request request) => rq.AddFile(Name.IsNull() ? pi.Name : Name, Convert.ToString(pi.GetValue(request)));
        }
        public class FileBinaryAttribute : ParameterAttribute
        {
            public override void Add(RestRequest rq, PropertyInfo pi, Request request)
            {
                var path = Convert.ToString(pi.GetValue(request));
                byte[] fileBytes = File.ReadAllBytes(path);
                rq.AddFile(Name.IsNull() ? pi.Name : Name, fileBytes, Path.GetFileName(path), "application/octet-stream");
            }
        }
        public class HeaderAttribute : Attribute
        {
            public string Name { set; get; }
        }
        public class SegmentAttribute : Attribute
        {
            public string Name { set; get; }
        }
        public interface IRequestBasicAuthentication
        {
            string ClientId      { set; get; }
            string ClientSercret { set; get; }
        }
        public interface IRequestBearerAuthorization
        {
            string AccessToken { set; get; }
        }

        public class Response<T> : Response
        {
            public T Data { set; get; }
        }
        public class Response
        {
            public HttpStatusCode  StatusCode        { get; set; }
            public ResponseStatus  ResponseStatus    { get; set; }
            public string          StatusDescription { set; get; }
            public ResponseMessage Message           { set; get; }
        }
        public interface IResponse 
        {
            string Message { set; get; }
        }
        public class ResponseMessage
        {
            [JsonProperty("error")] public ResponseMessageError Error { set; get; }
        }
        public class ResponseMessageError
        {
            [JsonProperty("code")]    public string Code    { set; get; }
            [JsonProperty("message")] public string Message { set; get; }
        }
    }
}
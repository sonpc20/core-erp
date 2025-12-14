using Core.Extensions;
using Core.Utility.IO;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Web.Http;

namespace Core.Web.Api
{
    public abstract class CoreApiController<TRequest, TResponse> : ApiController
        where TResponse : ResponseBase, new()
    {
        public TResponse Do([FromBody] TRequest param)
        {
            var response = new TResponse();

            try
            {
                param.ValidateAndThrowException(true);
                FillResponse(param, response);
            }
            catch (Exception ex)
            {
                response.Ok = false;

                if (ex.Is<IExceptionMessage>()) OnError(response, ex.As<IExceptionMessage>());
                else
                {
                    response.Code = "500";
                    response.Message = ex.Message;
                }

                // Log Request Response
                FileHelper.WriteLog($"----------------\nRequest: {param.ToJson()}\n----------------\nResponse: {response.ToJson()}\n-------------------\n{ex.Message}\n{ex.StackTrace}", "Logs", GetType().Name, true);
            }
            finally
            {
                Finnaly(response);
            }

            return response;
        }

        protected virtual void Finnaly(TResponse response) { }

        protected abstract void FillResponse(TRequest request, TResponse response);
        protected virtual void OnError(TResponse response, IExceptionMessage ex) => response.Message = ex.As<IExceptionMessage>().GetMsg();
    }
    public class ResponseBase
    {
        public bool Ok { set; get; } = true;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string Message { set; get; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string Code { set; get; }
    }
    public class RequestBase
    {
        public Device Device     { set; get; }
        public string DeviceId   { set; get; }
        public int    LanguageId { set; get; }
    }
}
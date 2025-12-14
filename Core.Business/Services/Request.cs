using System;

namespace Core.Business.Services
{
    public abstract class Request<TResponse> where TResponse : Response, new()
    {
        public string UserName { set; get; }
        public string Password { set; get; }
        public int CompanyId { set; get; }

        protected abstract void FillResponse(TResponse response);        

        public TResponse Process()
        {
            var response = new TResponse { };
            try
            {
                // Kiểm tra UserName, Password có hợp lệ
                // Hợp lệ xong thì mới điền response
                FillResponse(response);
            }
            catch (Exception ex)
            {
                response.Ok = false;
                response.Msg = ex.Message;
            }
            return response;
        }
    }
    public abstract class Response
    {
        public bool Ok { set; get; } = true;
        public string Msg { set; get; }
    }
}
using Core.Extensions;
using Core.Web.Api;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Core.Api.Drivers.Utilities
{
    public class ApiDriverBase
    {
        private string baseUrl = string.Empty;
        public string BaseUrl
        {
            set
            {
                if ((baseUrl = value).IsNotNull())
                {
                    try { Client.BaseAddress = new Uri(baseUrl); }
                    catch { }                    
                }
            }
            get => baseUrl;
        }
        protected HttpClient Client { set; get; } = CreateClient();
        protected static HttpClient CreateClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }
        protected TResponse Call<TRequest, TResponse>(string api, TRequest request, string token = "") where TResponse : ResponseBase
        {
            HttpClient client;
            if (token.IsNotNull())
            {
                client = CreateClient();
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("Token", token);
            }
            else client = Client;

            TResponse response = null;
            var responseMessage = client.PostAsJsonAsync(api, request).GetAwaiter().GetResult();
            if (responseMessage.IsSuccessStatusCode)
                response = responseMessage.Content.ReadAsAsync<TResponse>().GetAwaiter().GetResult();
            return response;
        }
    }
}
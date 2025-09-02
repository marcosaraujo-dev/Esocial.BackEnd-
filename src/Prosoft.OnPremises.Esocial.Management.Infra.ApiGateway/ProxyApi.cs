using Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway.Contracts;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway
{


    [ExcludeFromCodeCoverage]
    public class ProxyApi : IProxyApi
    {

        private readonly IHttpClientFactory _httpClientFactory;
        private const string Name = "proxy";
        public ProxyApi(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<HttpResponseMessage> DeleteAsync(string route)
        {
            var client = _httpClientFactory.CreateClient(Name);
            return await client.DeleteAsync(route);
        }

        public async Task<HttpResponseMessage> GetAsync(string route)
        {
            var client = _httpClientFactory.CreateClient(Name);
            return await client.GetAsync(route);
        }

        public async Task<HttpResponseMessage> PostAsync(string route, HttpContent content)
        {
            var client = _httpClientFactory.CreateClient(Name);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return await client.PostAsync(route, content);
        }

        public async Task<HttpResponseMessage> PutAsync(string route, HttpContent content)
        {
            var client = _httpClientFactory.CreateClient(Name);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return await client.PutAsync(route, content);
        }
    }
}

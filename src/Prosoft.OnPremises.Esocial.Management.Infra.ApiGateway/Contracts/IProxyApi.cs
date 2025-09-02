using System.Net.Http;
using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway.Contracts
{

    public interface IProxyApi
    {
        Task<HttpResponseMessage> GetAsync(string route);

        Task<HttpResponseMessage> PostAsync(string route, HttpContent content);

        Task<HttpResponseMessage> PutAsync(string route, HttpContent content);

        Task<HttpResponseMessage> DeleteAsync(string route);
    }
}

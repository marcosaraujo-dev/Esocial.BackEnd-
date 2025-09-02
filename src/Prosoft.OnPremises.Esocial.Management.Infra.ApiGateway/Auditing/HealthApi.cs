using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.ApiGateways;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Auditing;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway.Auditing
{

    [ExcludeFromCodeCoverage]
    public class HealthApi : IHealthApi
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ICallAudit _callAudit;
        private const string Name = "health";
        public HealthApi(IHttpClientFactory httpClientFactory, ICallAudit callAudit)
        {
            _httpClientFactory = httpClientFactory;
            _callAudit = callAudit;
        }

        public async Task<bool> GetAsync()
        {
            var client = _httpClientFactory.CreateClient(Name);
            client.Timeout = TimeSpan.FromSeconds(5);
            try
            {
                var response = await client.GetAsync(string.Empty);
                return response.IsSuccessStatusCode;
            }
            catch (TaskCanceledException exTimeOut)
            {
                _callAudit.Error(exTimeOut, "A requisição expirou (timeout). A API pode estar inacessível ou lenta.");
            }
            catch (Exception ex)
            {
                _callAudit.Error(ex, $"Erro ao verificar o status da API: {ex.Message}");
            }
            return false;
        }
    }
}

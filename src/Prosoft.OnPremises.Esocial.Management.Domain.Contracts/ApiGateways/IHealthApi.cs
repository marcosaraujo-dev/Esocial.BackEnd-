using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.ApiGateways
{

    public interface IHealthApi
    {
        Task<bool> GetAsync();
    }
}

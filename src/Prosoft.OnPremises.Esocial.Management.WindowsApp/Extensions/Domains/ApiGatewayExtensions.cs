using Microsoft.Extensions.DependencyInjection;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.ApiGateways;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders;
using Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway;
using Prosoft.OnPremises.Esocial.Management.Infra.ApiGateway.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Domains
{


    [ExcludeFromCodeCoverage]
    internal static class ApiGatewayExtensions
    {

        internal static IServiceCollection AddApiGateways(this IServiceCollection services, Func<string, string> config)
        {
            IUrlBuilder urlBuilder = null;



            //health
            return services
                .AddSingleton(config)
                .AddSingleton<IProxyApi, ProxyApi>();
                
        }
    }
}

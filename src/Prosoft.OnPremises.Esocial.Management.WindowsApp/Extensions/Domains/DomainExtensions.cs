using Microsoft.Extensions.DependencyInjection;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders;
using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Builders;
using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Contracts.Builders;
using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Managers;
using System.Diagnostics.CodeAnalysis;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Managers;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Domains
{

    [ExcludeFromCodeCoverage]
    internal static class DomainExtensions
    {
        internal static IServiceCollection AddDomain(this IServiceCollection services)
        {
            return services
                .AddSingleton<IArgumentBuilder, ArgumentBuilder>()
                .AddSingleton<IUrlBuilder, UrlBuilder>()
                 .AddSingleton<IXmlBuilder, XmlBuilder>()
                .AddSingleton<IMessageManager, MessageManager>()
                ;
        }
    }
}

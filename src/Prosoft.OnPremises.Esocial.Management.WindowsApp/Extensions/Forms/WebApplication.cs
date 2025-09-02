using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System;
using System.Configuration;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Hubs;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Domains;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Auditing;
using Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Auditing;
using System.Diagnostics.CodeAnalysis;
using System.Net.NetworkInformation;
using System.Linq;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Extensions.Forms
{

    [ExcludeFromCodeCoverage]
    public static class WebApplication
    {
        public static string GetDirectoryPath(string path)
        {
            var currentPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            return Path.Combine(currentPath, path);
        }
        public static IWebHost CreateBuilder(string[] args, int porta)
        {

            return new WebHostBuilder()
                .UseKestrel(o => o.ListenLocalhost(porta))
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                })
                .UseWebRoot(ZipFactory.Unzip(ConfigurationManager.AppSettings["webRoot"]))
                .UseContentRoot(Directory.GetCurrentDirectory())
                .ConfigureServices(services =>
                {
                    services.AddRouting();
                    services.AddSignalR();
                    services.AddMvcCore().AddJsonFormatters().AddFormatterMappings();

                    services
                        .AddSingleton<Func<string[]>>(() => args)
                        .AddSingleton<ICallAudit, CallAudit>()
                        .AddApiGateways(name => ConfigurationManager.AppSettings[name])
                        .AddDomain()
                        .AddForm()
                        ;
                })
                .Configure(app =>
                {
                    app.UseSignalR(endpoints =>
                    {
                        endpoints.MapHub<NotificationHub>("/notificationHub");
                    });
                    app.UseDefaultFiles();
                    app.UseStaticFiles();
                    app.UseMvc();
                }).Build();
        }


        const int DefaultPort = 9190;
        const int MaxPort = 9390;

        public static int UsePport()
        {
            IPGlobalProperties ipProperties = IPGlobalProperties.GetIPGlobalProperties();
            var usePort = ipProperties.GetActiveTcpListeners().Select(ep => ep.Port).ToHashSet();
            for (int port = DefaultPort; port <= MaxPort; port++)
            {
                if (!usePort.Contains(port))
                {
                    return port;
                }
            }

            return DefaultPort;
        }
    }
}

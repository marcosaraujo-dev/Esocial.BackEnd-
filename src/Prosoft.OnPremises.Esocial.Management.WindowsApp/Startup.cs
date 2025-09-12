using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Diagnostics;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public IHostingEnvironment Environment { get; }

        public Startup(IConfiguration configuration, IHostingEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Configurar MVC Core com JSON formatters
            services.AddMvcCore()
                .AddJsonFormatters()
                .AddFormatterMappings();

            // Configurar roteamento
            services.AddRouting();

            // Registrar configuração
            services.AddSingleton(Configuration);
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            // Configurar arquivos padrão (index.html)
            app.UseDefaultFiles();

            // Servir arquivos estáticos (React)
            app.UseStaticFiles();

            // Configurar MVC
            app.UseMvc();

            // Log de inicialização
            LogStartupInfo(env);
        }

        private void LogStartupInfo(IHostingEnvironment env)
        {
            try
            {
                var appName = Configuration["ApplicationSettings:Title"] ?? "Prosoft Gestão eSocial";
                var appVersion = Configuration["ApplicationSettings:Version"] ?? "1.0.0";

                Debug.WriteLine("=".PadRight(60, '='));
                Debug.WriteLine($"Aplicação: {appName}");
                Debug.WriteLine($"Versão: {appVersion}");
                Debug.WriteLine($"Ambiente: {env.EnvironmentName}");
                Debug.WriteLine($"Content Root: {env.ContentRootPath}");
                Debug.WriteLine("=".PadRight(60, '='));

                // Verificar arquivos críticos
                var wwwrootPath = Path.Combine(env.ContentRootPath, "wwwroot");
                var indexPath = Path.Combine(wwwrootPath, "index.html");

                if (File.Exists(indexPath))
                {
                    Debug.WriteLine($"index.html encontrado: {new FileInfo(indexPath).Length} bytes");
                }
                else
                {
                    Debug.WriteLine("AVISO: index.html não encontrado!");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao exibir informações de startup: {ex.Message}");
            }
        }
    }
}
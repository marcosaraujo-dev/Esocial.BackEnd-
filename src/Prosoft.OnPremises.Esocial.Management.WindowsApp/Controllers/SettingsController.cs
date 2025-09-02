using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Diagnostics;
using System.IO;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly IConfiguration configuration;

        public SettingsController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        [HttpGet]
        [Produces("application/json")]
        public IActionResult Get()
        {
            return Ok(new
            {
                Environment = configuration.GetValue<string>("ApplicationSettings:Environment") ?? "Desktop",
                Version = configuration.GetValue<string>("ApplicationSettings:Version") ?? "1.0.0",
                Title = configuration.GetValue<string>("ApplicationSettings:Title") ?? "Prosoft Gestão eSocial",
                CompanyName = configuration.GetValue<string>("ApplicationSettings:CompanyName") ?? "Prosoft",
                ProductName = configuration.GetValue<string>("ApplicationSettings:ProductName") ?? "Gestão eSocial",
                Machine = Environment.MachineName,
                Timestamp = DateTime.Now,
                Status = "Running"
            });
        }

        [HttpGet("health")]
        [Produces("application/json")]
        public IActionResult Health()
        {
            try
            {
                Debug.WriteLine("💊 Health check chamado");

                // Verificar se a pasta wwwroot existe
                var currentDir = Directory.GetCurrentDirectory();
                var wwwrootPath = Path.Combine(currentDir, "wwwroot");
                var wwwrootExists = Directory.Exists(wwwrootPath);

                // Verificar se o index.html existe
                var indexPath = Path.Combine(wwwrootPath, "index.html");
                var indexExists = wwwrootExists && System.IO.File.Exists(indexPath);

                var result = new
                {
                    Status = "Healthy",
                    Timestamp = DateTime.Now,
                    Version = configuration?.GetValue<string>("ApplicationSettings:Version") ?? "1.0.0",
                    Environment = configuration?.GetValue<string>("ApplicationSettings:Environment") ?? "Desktop",
                    Checks = new
                    {
                        WwwrootExists = wwwrootExists,
                        WwwrootPath = wwwrootPath,
                        IndexHtmlExists = indexExists,
                        ConfigurationLoaded = configuration != null,
                        CurrentDirectory = currentDir
                    }
                };

                Debug.WriteLine($"✅ Health check OK");
                return Ok(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Erro no Health check: {ex.Message}");

                return StatusCode(500, new
                {
                    Status = "Unhealthy",
                    Timestamp = DateTime.Now,
                    Error = ex.Message
                });
            }
        }

        [HttpGet("info")]
        [Produces("application/json")]
        public IActionResult Info()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var wwwrootPath = Path.Combine(currentDirectory, "wwwroot");

            return Ok(new
            {
                Application = new
                {
                    Name = configuration.GetValue<string>("ApplicationSettings:ProductName") ?? "Gestão eSocial",
                    Version = configuration.GetValue<string>("ApplicationSettings:Version") ?? "1.0.0",
                    Environment = configuration.GetValue<string>("ApplicationSettings:Environment") ?? "Desktop",
                    Company = configuration.GetValue<string>("ApplicationSettings:CompanyName") ?? "Prosoft"
                },
                System = new
                {
                    Machine = Environment.MachineName,
                    OS = Environment.OSVersion.ToString(),
                    DotNetVersion = Environment.Version.ToString(),
                    WorkingDirectory = currentDirectory,
                    WwwrootPath = wwwrootPath,
                    WwwrootExists = Directory.Exists(wwwrootPath)
                },
                Runtime = new
                {
                    Timestamp = DateTime.Now,
                    Uptime = Environment.TickCount,
                    ProcessorCount = Environment.ProcessorCount
                }
            });
        }
    }
}

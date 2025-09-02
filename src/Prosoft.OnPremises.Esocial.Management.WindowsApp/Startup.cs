using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.WindowsApp
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {

            services.AddRouting();
            services.AddMvcCore()
                .AddJsonFormatters()
                .AddFormatterMappings();
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseMvc();

            var applicationLifetime = app.ApplicationServices.GetRequiredService<Microsoft.AspNetCore.Hosting.IApplicationLifetime>();

            applicationLifetime.ApplicationStopping.Register(() =>
            {
                System.Diagnostics.Debug.WriteLine("🛑 ASP.NET Core ApplicationStopping event triggered");
            });

            applicationLifetime.ApplicationStopped.Register(() =>
            {
                System.Diagnostics.Debug.WriteLine("✅ ASP.NET Core ApplicationStopped event triggered");
            });
        }
    }
}

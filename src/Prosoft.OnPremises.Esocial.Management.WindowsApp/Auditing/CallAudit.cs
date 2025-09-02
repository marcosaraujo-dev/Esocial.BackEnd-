using Prosoft.OnPremises.Esocial.Management.WindowsApp.Factories;
using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Auditing;
using Serilog;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
namespace Prosoft.OnPremises.Esocial.Management.WindowsApp.Auditing
{

    [ExcludeFromCodeCoverage]
    public class CallAudit : ICallAudit
    {
        private readonly ILogger _logger;
        public CallAudit()
        {
            var dir = PathFactory.GetDirectoryPath(null, "Log");
            var logFile = Path.Combine(dir, "Prosoft.OnPremises.Esocial.Management-.log");
            _logger = new LoggerConfiguration()
                .WriteTo
                .File(logFile, rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }
        public void Error(Exception exception, string message, params string[] arguments)
        {
            _logger.Error(exception, "{message}-{arguments}", message, arguments);
        }
    }
}

namespace Prosoft.OnPremises.Esocial.Management.Domain.Domain.Builders
{
    using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders;
    using Prosoft.OnPremises.Esocial.Management.Domain.Domain.Contracts.Builders;
    using System;
    using System.Collections.Concurrent;
    using System.Security.Policy;


    public class UrlBuilder : IUrlBuilder
    {
        private readonly ConcurrentDictionary<string, Uri> _cache;

        private readonly string _port;
        private readonly string _serverApp;
        public UrlBuilder(IArgumentBuilder argumentBuilder, Func<string, string> config)
        {
            _cache = new ConcurrentDictionary<string, Uri>();
            _port = config("serverApplicationPort");
            _serverApp = (string.IsNullOrEmpty(argumentBuilder.Arguments.ServidorAplicacao) ? "localhost" : argumentBuilder.Arguments.ServidorAplicacao);
        }

        public Uri Create(string name)
        {
            return Create(name, $"{name}/");

        }

        public Uri Create(string name, string url)
        {
            if (_cache.TryGetValue(name, out Uri uri))
            {
                return uri;
            }

            return _cache.GetOrAdd(name, (key) =>
            {
                var servidorAppUrl = $"http://{_serverApp}:{_port}/api/v1/";
                return new Uri($"{servidorAppUrl}{url}");
            });
        }

        public Uri CreateUrlHealth()
        {
            string name = "health";
            if (_cache.TryGetValue(name, out Uri uri))
            {
                return uri;
            }

            return _cache.GetOrAdd(name, (key) =>
            {
                var servidorAppUrl = $"http://{_serverApp}:{_port}/health";
                return new Uri($"{servidorAppUrl}");
            });
        }
    }
}

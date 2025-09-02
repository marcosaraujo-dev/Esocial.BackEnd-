using System;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders
{

    public interface IUrlBuilder
    {
        Uri Create(string name);
        Uri Create(string name, string url);

        Uri CreateUrlHealth();
    }
}

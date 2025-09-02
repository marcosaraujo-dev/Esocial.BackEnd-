using Prosoft.OnPremises.Esocial.Management.Domain.Contracts.ViewModels;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Builders
{

    public interface IArgumentBuilder
    {
        Arguments Arguments { get; }

        string Args { get; }
    }
}

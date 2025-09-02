using System.Threading.Tasks;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Domain.Contracts.Builders
{

    public interface IXmlBuilder
    {
        void LogUserInfo(int port);

        (string pid, string port) GetUserInfo(string machineName, string code);
    }
}

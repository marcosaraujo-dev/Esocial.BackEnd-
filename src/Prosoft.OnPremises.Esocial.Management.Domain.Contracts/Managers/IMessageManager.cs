using System;

namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Managers
{

    public interface IMessageManager
    {
        void StartListener(Action<bool, Guid> message);
        void StopListener();
        void New();
        void Edit(Guid id);
    }
}

namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Auditing
{
    using System;

    public interface ICallAudit
    {
        void Error(Exception exception, string message, params string[] arguments);
    }
}

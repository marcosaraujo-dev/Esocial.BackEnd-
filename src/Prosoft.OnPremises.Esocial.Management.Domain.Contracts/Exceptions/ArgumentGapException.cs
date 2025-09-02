namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Exceptions
{
    using System;

    public sealed class ArgumentGapException : Exception
    {
        public ArgumentGapException(string message) : base(message)
        {

        }
        public override string ToString()
        {
            return Message;
        }
    }
}

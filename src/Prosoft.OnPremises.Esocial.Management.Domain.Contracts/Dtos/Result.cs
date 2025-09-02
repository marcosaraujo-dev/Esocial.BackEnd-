namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Dtos
{
    using System.Collections.Generic;

    public class Result
    {
        public virtual List<ErrorMessage> Errors { get; set; }

        public bool Success { get; set; }
    }

    public class Result<TValue> : Result
    {
        public TValue Data { get; set; }
    }
}

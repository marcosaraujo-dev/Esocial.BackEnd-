namespace Prosoft.OnPremises.Esocial.Management.Domain.Contracts.Dtos
{
    public class ErrorMessage
    {
        public ErrorMessage() : this(string.Empty)
        {

        }
        public ErrorMessage(string propertyName, string message)
        {
            PropertyName = propertyName;
            Message = message;

        }

        public ErrorMessage(string message) : this(string.Empty, message)
        {

        }

        public string PropertyName { get; set; }

        public string Message { get; set; }
    }
}

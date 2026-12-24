namespace EnumStructException.Exceptions;

/// <summary>Sifarişlə bağlı biznes qaydaları pozulduqda atılan exception.</summary>
public class InvalidOrderException : Exception
{
    public InvalidOrderException()
    {
    }

    public InvalidOrderException(string message)
        : base(message)
    {
    }

    public InvalidOrderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

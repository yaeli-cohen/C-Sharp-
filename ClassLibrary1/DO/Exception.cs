namespace DalApi;

public class IdNotFoundException : Exception
{
    public IdNotFoundException(string message)
        : base(message) { }

    public IdNotFoundException(string message, Exception innerException)
        : base(message, innerException) { }
}

public class IdExistsException : Exception
{
    public IdExistsException(string message)
    : base(message) { }

    public IdExistsException(string message, Exception innerException) : base(message, innerException) { }
}

public class InvalidFieldsException : Exception
{
    public InvalidFieldsException(string message)
    : base(message) { }

    public InvalidFieldsException(string message, Exception innerException) : base(message, innerException) { }
}

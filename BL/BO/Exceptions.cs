namespace BO;

[Serializable]
public class BlIdNotFoundException : Exception
{
    public BlIdNotFoundException(string message)
        : base(message) { }
    public BlIdNotFoundException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlIdExistsException : Exception
{
    public BlIdExistsException(string message)
        : base(message) { }
    public BlIdExistsException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlInvalidFieldsException : Exception
{
    public BlInvalidFieldsException(string message)
        : base(message) { }
    public BlInvalidFieldsException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlNotFoundException : Exception
{
    public BlNotFoundException(string message)
        : base(message) { }
    public BlNotFoundException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlExistsException : Exception
{
    public BlExistsException(string message)
        : base(message) { }
    public BlExistsException(string message, Exception innerException)
        : base(message, innerException) { }
}

[Serializable]
public class BlInvalidInputException : Exception
{
    public BlInvalidInputException(string message)
        : base(message) { }
    public BlInvalidInputException(string message, Exception innerException)
        : base(message, innerException) { }
}
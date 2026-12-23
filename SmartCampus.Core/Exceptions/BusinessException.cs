namespace SmartCampus.Core.Exceptions;

public enum ErrorKind { Validation, Unauthorized, Forbidden, NotFound, Conflict }

public class BusinessException(ErrorKind kind, string message) : Exception(message)
{
    public ErrorKind Kind { get; } = kind;
}

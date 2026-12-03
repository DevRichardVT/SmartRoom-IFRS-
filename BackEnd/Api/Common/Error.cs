namespace Api.Common;

public enum ErrorType { Validation, NotFound, Conflict, Forbidden, Unauthorized }

public sealed record Error(ErrorType Type, string Message, IReadOnlyDictionary<string, string[]>? Fields = null)
{
    public static Error NotFound(string message) => new(ErrorType.NotFound, message);
    public static Error Conflict(string message) => new(ErrorType.Conflict, message);
    public static Error Forbidden(string message) => new(ErrorType.Forbidden, message);
    public static Error Unauthorized(string message) => new(ErrorType.Unauthorized, message);
    public static Error Validation(string message, IReadOnlyDictionary<string, string[]>? fields = null) => new(ErrorType.Validation, message, fields);
}

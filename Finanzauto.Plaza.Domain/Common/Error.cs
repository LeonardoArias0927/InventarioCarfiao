namespace Finanzauto.Plaza.Domain.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    BadRequest,
    InternalServerError
}

/// <summary>
/// Representa un error de dominio/aplicación, usado junto con <see cref="Result{T}"/>.
/// </summary>
public sealed class Error
{
    public string Code { get; }

    public string Message { get; }

    public ErrorType Type { get; }

    private Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }

    public static Error Validation(string message, string code = "Validation") => new(code, message, ErrorType.Validation);

    public static Error NotFound(string message, string code = "NotFound") => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string message, string code = "Conflict") => new(code, message, ErrorType.Conflict);

    public static Error Unauthorized(string message, string code = "Unauthorized") => new(code, message, ErrorType.Unauthorized);

    public static Error Forbidden(string message, string code = "Forbidden") => new(code, message, ErrorType.Forbidden);

    public static Error BadRequest(string message, string code = "BadRequest") => new(code, message, ErrorType.BadRequest);

    public static Error InternalServerError(string message, string code = "InternalServerError") => new(code, message, ErrorType.InternalServerError);

    public override string ToString() => Message;
}

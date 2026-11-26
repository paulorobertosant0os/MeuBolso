namespace MeuBolso.Application.Common.Exceptions;

public sealed class RequestValidationException : Exception
{
    public RequestValidationException(string field, string message) : this(new Dictionary<string, string[]> { [field] = [message] })
    {
    }

    public RequestValidationException(IReadOnlyDictionary<string, string[]> errors) : base("Um ou mais campos são inválidos")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}

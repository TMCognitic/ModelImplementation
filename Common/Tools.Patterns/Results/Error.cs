namespace Tools.Patterns.Results;

public class Error
{
    public static Error None = new Error("", "");

    public static Error Create(string code, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code, "code");
        ArgumentException.ThrowIfNullOrWhiteSpace(message, "message");
        return new Error(code, message);
    }

    public string Code { get; }
    public string Message { get; }
    private Error(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public override string ToString()
    {
        return $"{Code} : {Message}";
    }
}

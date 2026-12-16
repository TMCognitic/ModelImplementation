namespace Tools.Patterns.Results;

public class Result
{
    public static implicit operator Result(Error e)
    {
        return Failure(e);
    }

    public static implicit operator Result(Exception e)
    {
        return Failure(Error.Create($"UnhandledException.{e.GetType().Name}", e.Message));
    }

    public static Result Success()
    {
        return new Result(Error.None);
    }

    public static Result Failure(Error error)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error.Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(error.Message);

        return new Result(error);
    }

    public bool IsSuccess => Error == Error.None;
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    private Result(Error error)
    {
        Error = error;
    }
}

public class Result<T>
{
    public static implicit operator Result<T>(Error e)
    {
        return Failure(e);
    }

    public static implicit operator Result<T>(Exception e)
    {
        return Failure(Error.Create($"UnhandledException.{e.GetType().Name}", e.Message));
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value, Error.None);
    }

    public static Result<T> Failure(Error error)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error.Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(error.Message);

        return new Result<T>(default!, error);
    }

    public bool IsSuccess => Error == Error.None;
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public T Value => IsSuccess ? field : throw new InvalidOperationException("Pas de valeur en cas d'échec");

    private Result(T value, Error error)
    {
        Value = value;
        Error = error;
    }
}
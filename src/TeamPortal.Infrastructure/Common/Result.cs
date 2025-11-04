using TeamPortal.Application.Common;

namespace TeamPortal.Infrastructure.Common;
public class Result<T>: IResult<T>
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public T? Value { get; private set; }

    private Result(T? value, bool status, string? error)
    {
        Value = value;
        IsSuccess = status;
        Error = error;
    }

    public static Result<T> Success(T value) => new(value, true, null);
    public static Result<T> Failure(string error) => new(default, false, error);
}
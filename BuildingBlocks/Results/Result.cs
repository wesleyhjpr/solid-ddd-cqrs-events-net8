using BuildingBlocks.Validation;

namespace BuildingBlocks.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyCollection<Notification> Errors { get; }

    protected Result(bool isSuccess, IEnumerable<Notification>? errors = null)
    {
        IsSuccess = isSuccess;
        Errors = (errors ?? Array.Empty<Notification>()).ToArray();
    }

    public static Result Success() => new(true);
    public static Result Failure(params Notification[] errors) => new(false, errors);
    public static Result Failure(IEnumerable<Notification> errors) => new(false, errors);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, IEnumerable<Notification>? errors = null)
        : base(isSuccess, errors) => Value = value;

    public static Result<T> Success(T value) => new(true, value);
    public static new Result<T> Failure(params Notification[] errors) => new(false, default, errors);
    public static new Result<T> Failure(IEnumerable<Notification> errors) => new(false, default, errors);
}

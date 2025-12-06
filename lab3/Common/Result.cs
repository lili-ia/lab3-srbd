namespace lab3.Common;

public class Result<T>
{
    public T? Value { get; }
    
    public bool Success { get; }
    
    public string? ErrorMessage { get; }
    
    public ErrorType? ErrorType { get; }

    private Result(T value)
    {
        Value = value;
        Success = true;
    }

    private Result(string errorMessage, ErrorType errorType)
    {
        ErrorMessage = errorMessage;
        ErrorType = errorType;
        Success = false;
    }
    
    public static Result<T> SuccessResult(T value) => new(value);
    
    public static Result<T> FailureResult(string errorMessage, ErrorType errorType = Common.ErrorType.Unknown)
        => new(errorMessage, errorType);

    public static Result<T> InternalServerError() =>
        new("An internal error occured. Please, try later.", Common.ErrorType.ServerError);
}

public class Result
{
    public bool Success { get; }
    
    public string? ErrorMessage { get; }
    
    public ErrorType? ErrorType { get; }

    private Result()
    {
        Success = true;
    }

    private Result(string errorMessage, ErrorType errorType)
    {
        ErrorMessage = errorMessage;
        ErrorType = errorType;
        Success = false;
    }
    
    public static Result FailureResult(string errorMessage, ErrorType errorType = Common.ErrorType.Unknown)
        => new(errorMessage, errorType);

    public static Result InternalServerError() =>
        new("An internal error occured. Please, try later.", Common.ErrorType.ServerError);
    
    public static Result NoContentResult() => new(); 
}

public enum ErrorType
{
    NotFound,
    Validation,
    ServerError,
    Unknown, 
    Unauthorized, 
    Forbidden,
    Conflict
}
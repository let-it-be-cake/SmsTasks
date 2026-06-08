namespace SmsTask.CLI.DTOs;

public class OperationResult<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public IEnumerable<string>? Errors { get; set; }

    public static OperationResult<T> Success(T data, string? message = null)
    {
        return new OperationResult<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message
        };
    }

    public static OperationResult<T> Failure(string message, IEnumerable<string>? errors = null)
    {
        return new OperationResult<T>
        {
            IsSuccess = false,
            Message = message,
            Errors = errors
        };
    }
}

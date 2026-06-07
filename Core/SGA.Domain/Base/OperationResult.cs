namespace SGA.Domain.Base;

public class OperationResult
{
    public bool Success { get; private set; }
    public string? Message { get; private set; }

    public static OperationResult Ok() => new() { Success = true };
    public static OperationResult Fail(string message) => new() { Success = false, Message = message };
}

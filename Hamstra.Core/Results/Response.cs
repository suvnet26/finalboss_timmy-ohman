namespace Hamstra.Core.Results;

public readonly struct Response(ResponseStatus status, string? message = "")
{
	public readonly ResponseStatus Status = status;
	public readonly string Message = message ?? string.Empty;
}


public readonly struct Response<T>(ResponseStatus status, T payload, string? message = "")
{
	public readonly ResponseStatus Status = status;
	public readonly T Payload = payload;
	public readonly string Message = message ?? string.Empty;
}
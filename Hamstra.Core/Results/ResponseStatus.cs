namespace Hamstra.Core.Results;

public enum ResponseStatus
{
	/// <summary>Default fallback.</summary>
	None = 0,
	/// <summary>Executed expectedly.</summary>
	Success = 1,
	/// <summary>Failed because of bad arguments or collision.</summary>
	Failed = 2,
	/// <summary>Failed unexpectedly.</summary>
	Error = 3
}
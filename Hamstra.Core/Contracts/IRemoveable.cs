namespace Hamstra.Core.Models;

public interface IRemoveable
{
	public DateTime? RemovedAt { get; set; }
	public bool IsRemoved => RemovedAt.HasValue;
}
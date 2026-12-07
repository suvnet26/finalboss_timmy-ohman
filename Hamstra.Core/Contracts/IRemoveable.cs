namespace Hamstra.Core.Contracts;

public interface IRemoveable
{
	public DateTime? RemovedAt { get; set; }
}

public static class RemoveableExtensions
{
	public static bool IsRemoved(this IRemoveable entity) => entity.RemovedAt.HasValue;
}
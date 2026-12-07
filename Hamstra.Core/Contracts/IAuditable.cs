namespace Hamstra.Core.Contracts;

/*
	Usage notes:
		When creating a new entity with the intention of adding it to the db, 
		make sure to set the UpdatedAt timestamp to the same as CreatedAt.
		That way any row that has (CreatedAt = UpdatedAt) can be assumed untouched.
*/

public interface IAuditable
{
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
}

public static class AuditableExtensions
{
	public static bool HasBeenUpdated(this IAuditable entity) => !(entity.CreatedAt == entity.UpdatedAt);
}
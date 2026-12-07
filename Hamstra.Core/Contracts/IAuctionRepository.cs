using Hamstra.Core.Models;
using Hamstra.Core.Results;

namespace Hamstra.Core.Contracts;

public interface IAuctionRepository
{
	// This does not scale since we use LINQ for the entire DB.
	// We should be passing a limit and an offset if we're doing this correctly.
	LightAuction[] GetAll();
	Auction? GetById(int id);

	public Response EndAuction(int id);

	/// <summary>
	/// Adds an auction to the repository and returns its Id.
	/// </summary>
	/// <returns>The ID of the newly created auction. Defaults to <c>-1</c> on fail.</returns>
	public Response<int> CreateAuction(CreateAuctionRequest request);
}
using Pulsant.Api.Models.Services;
using Refit;

namespace Pulsant.Api.Interfaces;

/// <summary>The services on your Pulsant account (<c>services</c>).</summary>
public interface IServices
{
	/// <summary>Lists services (<c>GET services</c>).</summary>
	/// <param name="options">Type and text filters and paging; <see langword="null"/> for the first 50 of every type.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of services.</returns>
	/// <remarks>Pulsant answers 400 for invalid filters or paging values.</remarks>
	[Get("services")]
	Task<ServiceList> ListAsync([Query] ServiceListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a service and its type-specific details (<c>GET services/{id}</c>).</summary>
	/// <param name="serviceId">The service's ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The service and its details.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ID does not exist or is not on your account, and 403 when it is but your user may not
	/// view its details.
	/// </remarks>
	[Get("services/{serviceId}")]
	Task<ServiceDetails> GetAsync(long serviceId, CancellationToken cancellationToken);

	/// <summary>Changes a service's short description (<c>PUT services/{id}</c>).</summary>
	/// <param name="serviceId">The service's ID.</param>
	/// <param name="request">The new description.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The edited service and Pulsant's confirmation, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ID does not exist or is not on your account, and 403 when it is but your user may not
	/// edit it (<see cref="Service.CanEdit"/>).
	/// </remarks>
	[Put("services/{serviceId}")]
	Task<ServiceResult?> UpdateDescriptionAsync(long serviceId, [Body] ServiceDescriptionRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// The POST form of <see cref="UpdateDescriptionAsync"/> (<c>POST services/{id}/edit</c>), for networks that block PUT.
	/// </summary>
	/// <param name="serviceId">The service's ID.</param>
	/// <param name="request">The new description.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The edited service and Pulsant's confirmation, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>The same errors as <see cref="UpdateDescriptionAsync"/>.</remarks>
	[Post("services/{serviceId}/edit")]
	Task<ServiceResult?> UpdateDescriptionViaPostAsync(long serviceId, [Body] ServiceDescriptionRequest request, CancellationToken cancellationToken);
}

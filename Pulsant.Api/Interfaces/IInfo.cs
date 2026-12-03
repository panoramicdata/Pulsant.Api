using Pulsant.Api.Models.Info;
using Refit;

namespace Pulsant.Api.Interfaces;

/// <summary>Information about the API itself.</summary>
public interface IInfo
{
	/// <summary>Gets the API version (<c>GET version</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The API version.</returns>
	[Get("version")]
	Task<ApiVersion> GetVersionAsync(CancellationToken cancellationToken);
}

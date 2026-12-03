using Pulsant.Api.Interfaces;

namespace Pulsant.Api;

public sealed partial class PulsantClient
{
	/// <summary>Information about the API itself (<c>version</c>).</summary>
	public IInfo Info => field ??= For<IInfo>();
}

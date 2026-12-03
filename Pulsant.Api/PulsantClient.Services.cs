using Pulsant.Api.Interfaces;

namespace Pulsant.Api;

public sealed partial class PulsantClient
{
	/// <summary>The services on your account (<c>services</c>).</summary>
	public IServices Services => field ??= For<IServices>();
}

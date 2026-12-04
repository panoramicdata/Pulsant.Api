using Pulsant.Api.Interfaces;

namespace Pulsant.Api;

public sealed partial class PulsantClient
{
	/// <summary>Your support tickets (<c>tickets</c>).</summary>
	public ITickets Tickets => field ??= For<ITickets>();
}

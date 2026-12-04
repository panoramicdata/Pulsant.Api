using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Tickets;

/// <summary>The state of a ticket (<c>status</c>).</summary>
public enum TicketStatus
{
	/// <summary>A status this library does not recognise.</summary>
	Unknown = 0,

	/// <summary>The ticket is open (<c>open</c>).</summary>
	[JsonStringEnumMemberName("open")]
	Open,

	/// <summary>Pulsant has resolved the ticket (<c>resolved</c>).</summary>
	[JsonStringEnumMemberName("resolved")]
	Resolved,

	/// <summary>The ticket is closed and takes no more replies or subscriber changes (<c>closed</c>).</summary>
	[JsonStringEnumMemberName("closed")]
	Closed
}

using System.Net;
using Pulsant.Api.Models.Tickets;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

/// <summary>Every error code Pulsant documents for each <c>tickets</c> operation, raised with its <c>{"error":"..."}</c> text.</summary>
public partial class TicketsTests
{
	private static readonly Dictionary<string, Func<PulsantClient, CancellationToken, Task>> Operations = new()
	{
		["List"] = (c, ct) => c.Tickets.ListAsync(new TicketListOptions { Limit = 0 }, ct),
		["Create"] = (c, ct) => c.Tickets.CreateAsync(FullCreate, ct),
		["Get"] = (c, ct) => c.Tickets.GetAsync("12345678", null, ct),
		["Reply"] = (c, ct) => c.Tickets.ReplyAsync("12345678", Reply, ct),
		["AddSubscriber"] = (c, ct) => c.Tickets.AddSubscriberAsync("12345678", NewSubscriber, ct),
		["RemoveSubscriber"] = (c, ct) => c.Tickets.RemoveSubscriberAsync("12345678", Subscriber, ct),
		["RemoveSubscriberViaPost"] = (c, ct) => c.Tickets.RemoveSubscriberViaPostAsync("12345678", Subscriber, ct)
	};

	// The live API's texts where they have been seen; the rest are invented in the same style.
	[Theory]
	[InlineData("List", HttpStatusCode.BadRequest, "Invalid status given, must be one or more of: open, resolved, closed")]
	[InlineData("Create", HttpStatusCode.Forbidden, "Too many tickets created, please try again later")]
	[InlineData("Create", HttpStatusCode.BadRequest, "Subject is required")]
	[InlineData("Get", HttpStatusCode.NotFound, "Ticket with given ID does not exist or you are not permitted to view")]
	[InlineData("Get", HttpStatusCode.BadRequest, "Invalid order given, must be one of: oldest, newest")]
	[InlineData("Reply", HttpStatusCode.NotFound, "Ticket with given ID does not exist or you are not permitted to view")]
	[InlineData("Reply", HttpStatusCode.Forbidden, "Ticket is closed")]
	[InlineData("Reply", HttpStatusCode.BadRequest, "Message is required")]
	[InlineData("AddSubscriber", HttpStatusCode.NotFound, "Ticket with given ID does not exist or you are not permitted to view")]
	[InlineData("AddSubscriber", HttpStatusCode.Forbidden, "Ticket is closed")]
	[InlineData("AddSubscriber", HttpStatusCode.BadRequest, "Invalid subscriber given")]
	[InlineData("RemoveSubscriber", HttpStatusCode.NotFound, "Subscriber does not exist")]
	[InlineData("RemoveSubscriber", HttpStatusCode.Forbidden, "Ticket is closed")]
	[InlineData("RemoveSubscriberViaPost", HttpStatusCode.NotFound, "Subscriber does not exist")]
	[InlineData("RemoveSubscriberViaPost", HttpStatusCode.Forbidden, "Ticket is closed")]
	public Task Operation_DocumentedError_RaisesIt(string operation, HttpStatusCode status, string message)
		=> TestClient.ShouldFailAsync(Operations[operation], status, $$"""{"error":"{{message}}"}""", message);
}

using Pulsant.Api.Models.Tickets;
using Refit;

namespace Pulsant.Api.Interfaces;

/// <summary>
/// Your support tickets with Pulsant (<c>tickets</c>). Ticket IDs are strings: either a number such as <c>12345678</c> or
/// text such as <c>CS1234567</c>.
/// </summary>
/// <remarks>Every change made here reaches Pulsant's support staff.</remarks>
public interface ITickets
{
	/// <summary>Lists tickets (<c>GET tickets</c>).</summary>
	/// <param name="options">
	/// Status, filter and subject search, order and paging; <see langword="null"/> for the first 50 open and resolved
	/// tickets, by creation time.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of tickets.</returns>
	/// <remarks>
	/// Pulsant answers 400 for an invalid status, filter, order or paging value. The status filter applies to tickets with
	/// numeric IDs only; tickets with IDs such as <c>CS1234567</c> are listed whatever their status.
	/// </remarks>
	[Get("tickets")]
	Task<TicketList> ListAsync([Query] TicketListOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Raises a new ticket (<c>POST tickets</c>), which notifies Pulsant's support (or finance) team and the
	/// <see cref="TicketCreateRequest.Email"/> addresses.
	/// </summary>
	/// <param name="request">The subject, first message, team, addresses to notify and service.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>
	/// The new ticket, whose <see cref="Ticket.Id"/> identifies it, or <see langword="null"/> if Pulsant answers without a
	/// body.
	/// </returns>
	/// <remarks>
	/// Ticket creation is rate-limited: Pulsant answers 403 when the limit is hit, and 400 for an invalid request. Only
	/// <c>ticket.id</c> of the response is documented; the rest of its shape has not been verified live.
	/// </remarks>
	[Post("tickets")]
	Task<TicketResult?> CreateAsync([Body] TicketCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a ticket and one page of its events, such as messages (<c>GET tickets/{id}</c>).</summary>
	/// <param name="ticketId">The ticket's ID, such as <c>12345678</c> or <c>CS1234567</c>.</param>
	/// <param name="options">
	/// The order and paging of the events; <see langword="null"/> for the first 500, oldest first. Pulsant ignores them for
	/// tickets with IDs such as <c>CS1234567</c>, returning every event unpaged.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ticket and its events.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ID does not exist or you may not view it, and 400 for an invalid order or paging value.
	/// </remarks>
	[Get("tickets/{ticketId}")]
	Task<TicketDetails> GetAsync(string ticketId, [Query] TicketDetailsOptions? options, CancellationToken cancellationToken);

	/// <summary>Replies to a ticket (<c>POST tickets/{id}</c>), which notifies Pulsant's staff and the ticket's subscribers.</summary>
	/// <param name="ticketId">The ticket's ID.</param>
	/// <param name="request">The reply.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>What Pulsant answers, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ID does not exist or you may not view it, 403 when the ticket is closed, and 400 for an
	/// invalid request. The response shape has not been verified live.
	/// </remarks>
	[Post("tickets/{ticketId}")]
	Task<TicketResult?> ReplyAsync(string ticketId, [Body] TicketReplyRequest request, CancellationToken cancellationToken);

	/// <summary>Adds an email address to a ticket's subscribers (<c>POST tickets/{id}/subscribers</c>).</summary>
	/// <param name="ticketId">The ticket's ID.</param>
	/// <param name="request">The address to add.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>What Pulsant answers, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ID does not exist or you may not view it, 403 when the ticket is closed, and 400 for an
	/// invalid address. The response shape has not been verified live.
	/// </remarks>
	[Post("tickets/{ticketId}/subscribers")]
	Task<TicketResult?> AddSubscriberAsync(string ticketId, [Body] TicketSubscriberRequest request, CancellationToken cancellationToken);

	/// <summary>Removes an email address from a ticket's subscribers (<c>DELETE tickets/{id}/subscribers/{subscriber}</c>).</summary>
	/// <param name="ticketId">The ticket's ID.</param>
	/// <param name="subscriber">The email address to remove; it is escaped as one path segment.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>What Pulsant answers, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>
	/// Pulsant answers 404 when the ticket or subscriber does not exist or you may not view the ticket, and 403 when the
	/// ticket is closed. The response shape has not been verified live.
	/// </remarks>
	[Delete("tickets/{ticketId}/subscribers/{subscriber}")]
	Task<TicketResult?> RemoveSubscriberAsync(string ticketId, string subscriber, CancellationToken cancellationToken);

	/// <summary>
	/// The POST form of <see cref="RemoveSubscriberAsync"/> (<c>POST tickets/{id}/subscribers/{subscriber}/delete</c>), for
	/// networks that block DELETE.
	/// </summary>
	/// <param name="ticketId">The ticket's ID.</param>
	/// <param name="subscriber">The email address to remove; it is escaped as one path segment.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>What Pulsant answers, or <see langword="null"/> if it answers without a body.</returns>
	/// <remarks>The same errors as <see cref="RemoveSubscriberAsync"/>. The response shape has not been verified live.</remarks>
	[Post("tickets/{ticketId}/subscribers/{subscriber}/delete")]
	Task<TicketResult?> RemoveSubscriberViaPostAsync(string ticketId, string subscriber, CancellationToken cancellationToken);
}

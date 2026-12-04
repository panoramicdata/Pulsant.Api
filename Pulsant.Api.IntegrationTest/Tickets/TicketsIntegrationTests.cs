using Pulsant.Api.Models.Tickets;

namespace Pulsant.Api.IntegrationTest.Tickets;

/// <summary>
/// Reads only: ticket writes reach Pulsant's support staff and are never run live. Assertions look at projected values
/// (counts, statuses, flags), never whole tickets or events, so a failure does not print ticket text or addresses.
/// </summary>
[Collection(PulsantTestGroup.Name)]
public class TicketsIntegrationTests(PulsantFixture fixture)
{
	private static readonly TicketStatus[] AllStatuses = [TicketStatus.Open, TicketStatus.Resolved, TicketStatus.Closed];

	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task ListAsync_ReturnsTicketsAndHonoursTheLimit()
	{
		var page = await fixture.Client.Tickets.ListAsync(new TicketListOptions { Statuses = AllStatuses, Limit = 1 }, Ct);

		page.Results.Should().Be(page.Tickets.Count).And.Be(1);
		page.Tickets.Select(t => string.IsNullOrEmpty(t.Id)).Should().AllBeEquivalentTo(false);
		page.Tickets.Select(t => t.Created.HasValue).Should().AllBeEquivalentTo(true);
		page.Tickets.Select(t => AllStatuses.Contains(t.Status ?? TicketStatus.Unknown)).Should().AllBeEquivalentTo(true);
	}

	/// <summary>
	/// Pulsant applies the status filter to numeric-ID tickets only: CS tickets are listed whatever their status (seen
	/// 2026-12-04), so only the numeric ones are checked. A non-empty result shows Pulsant accepted the comma-separated
	/// list (no 400) and did not read only its first value, which matches none of this account's numeric tickets; it does
	/// not rule out reading only the last.
	/// </summary>
	[Fact]
	public async Task ListAsync_FiltersNumericTicketsByStatus()
	{
		var page = await fixture.Client.Tickets.ListAsync(
			new TicketListOptions { Statuses = [TicketStatus.Resolved, TicketStatus.Closed], Order = TicketListOrder.Updated, Limit = 200 },
			Ct);

		var numeric = page.Tickets.Where(t => IsNumeric(t.Id)).Select(t => t.Status).ToList();
		numeric.Count.Should().BePositive();
		numeric.Select(s => s is TicketStatus.Resolved or TicketStatus.Closed).Should().AllBeEquivalentTo(true);
	}

	[Fact]
	public async Task GetAsync_NumericTicket_PagesItsEvents()
	{
		var ticketId = await FindNumericTicketIdAsync();

		var first = await fixture.Client.Tickets.GetAsync(ticketId, new TicketDetailsOptions { Limit = 1 }, Ct);

		(first.Ticket!.Id == ticketId).Should().BeTrue("the ticket asked for is returned");
		first.Results.Should().Be(first.Events.Count).And.BeLessThanOrEqualTo(1);
		first.Events.Select(e => string.IsNullOrEmpty(e.Id)).Should().AllBeEquivalentTo(false);
		if (first.NextOffset is { } next)
		{
			var second = await fixture.Client.Tickets.GetAsync(ticketId, new TicketDetailsOptions { Limit = 1, Offset = next }, Ct);

			second.Results.Should().Be(second.Events.Count).And.BeLessThanOrEqualTo(1);
			second.Events.Any(e => first.Events.Any(f => f.Id == e.Id)).Should().BeFalse("the next page holds different events");
		}
	}

	[Fact]
	public async Task GetAsync_UnknownTicket_Raises404()
	{
		var act = () => fixture.Client.Tickets.GetAsync("0", null, Ct);

		(await act.Should().ThrowAsync<PulsantApiException>()).Which.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
	}

	private async Task<string> FindNumericTicketIdAsync()
	{
		var page = await fixture.Client.Tickets.ListAsync(new TicketListOptions { Statuses = AllStatuses, Limit = 200 }, Ct);
		var ticketId = page.Tickets.Select(t => t.Id).FirstOrDefault(IsNumeric);
		(ticketId is not null).Should().BeTrue("the account has a ticket with a numeric ID");
		return ticketId!;
	}

	private static bool IsNumeric(string? ticketId) => ticketId is { Length: > 0 } && ticketId.All(char.IsAsciiDigit);
}

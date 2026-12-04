using System.Net;
using Pulsant.Api.Models.Tickets;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

/// <summary>The <c>tickets</c> operations: listing and raising tickets here, the rest in the other partial files.</summary>
public partial class TicketsTests
{
	// Invented values in the shapes the live API returns. A numeric-ID ticket, updated in summer (BST, +01:00).
	private const string NumericTicketJson = """
		{"id":12345678,"subject":"Example disk alert","created":"2026-06-01 10:00:00","created-iso8601":"2026-06-01T10:00:00+01:00","status":"open","subscribers":["ops@example.com","noc@example.com"],"awaiting":true,"mine":false,"updated":"2026-06-02 15:30:00"}
		""";

	// A CS ticket raised in winter (GMT), with no "updated" field.
	private const string CsTicketJson = """
		{"id":"CS1234567","subject":"Example power query","created":"2026-01-10 09:00:00","created-iso8601":"2026-01-10T09:00:00+00:00","status":"closed","subscribers":[],"awaiting":false,"mine":true}
		""";

	private const string ListJson = """{"results":2,"previousoffset":null,"nextoffset":2,"tickets":[""" + NumericTicketJson + "," + CsTicketJson + "]}";

	private const string CreatedJson = """{"ticket":{"id":12345678},"message":"Ticket has been created","status":"ok"}""";

	private static TicketCreateRequest FullCreate => new()
	{
		Subject = "Example disk alert",
		Message = "Disk 2 reports errors.",
		Team = TicketTeam.Finance,
		Email = "ops@example.com;noc@example.com",
		ServiceId = 1000001
	};

	[Fact]
	public async Task ListAsync_SendsTheFiltersOrderAndPaging()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Tickets.ListAsync(
				new TicketListOptions
				{
					Statuses = [TicketStatus.Open, TicketStatus.Resolved],
					Filters = [TicketFilter.Mine, TicketFilter.Awaiting],
					Search = "disk & power",
					Order = TicketListOrder.Updated,
					Limit = 10,
					Offset = 20
				},
				ct),
			ListJson);

		call.ShouldBe(
			HttpMethod.Get,
			"/api/tickets",
			"?status=open%2Cresolved&filter=mine%2Cawaiting&search=disk%20%26%20power&order=updated&limit=10&offset=20");
	}

	[Fact]
	public async Task ListAsync_SendsEachStatusAndOrderByItsWireName()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Tickets.ListAsync(new TicketListOptions { Statuses = [TicketStatus.Closed], Order = TicketListOrder.Created }, ct),
			ListJson);

		call.ShouldBe(HttpMethod.Get, "/api/tickets", "?status=closed&order=created");
	}

	[Fact]
	public async Task ListAsync_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.ListAsync(null, ct), ListJson);

		call.ShouldBe(HttpMethod.Get, "/api/tickets");
	}

	[Fact]
	public async Task ListAsync_MapsThePageAndEveryTicketField()
	{
		var page = await TestClient.ReadAsync((client, ct) => client.Tickets.ListAsync(null, ct), ListJson);

		page.Results.Should().Be(2);
		page.PreviousOffset.Should().BeNull();
		page.NextOffset.Should().Be(2);
		page.Tickets.Should().HaveCount(2);
		ShouldBeTheNumericTicket(page.Tickets[0]);
		ShouldBeTheCsTicket(page.Tickets[1]);
		page.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public async Task ListAsync_ReadsAnUnrecognisedStatusAsUnknown()
	{
		var page = await TestClient.ReadAsync(
			(client, ct) => client.Tickets.ListAsync(null, ct),
			"""{"results":1,"tickets":[{"id":"CS7654321","status":"pending"}]}""");

		page.Tickets.Should().ContainSingle().Which.Status.Should().Be(TicketStatus.Unknown);
	}

	[Fact]
	public async Task CreateAsync_SendsPostWithEveryField()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.CreateAsync(FullCreate, ct), CreatedJson);

		call.ShouldBe(
			HttpMethod.Post,
			"/api/tickets",
			body: """{"subject":"Example disk alert","message":"Disk 2 reports errors.","team":"finance","email":"ops@example.com;noc@example.com","serviceid":1000001}""");
	}

	[Fact]
	public async Task CreateAsync_OmitsUnsetOptionalFields()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Tickets.CreateAsync(new TicketCreateRequest { Subject = "Example query", Message = "Hello.", Team = TicketTeam.Support }, ct),
			CreatedJson);

		call.ShouldBe(HttpMethod.Post, "/api/tickets", body: """{"subject":"Example query","message":"Hello.","team":"support"}""");
	}

	[Fact]
	public async Task CreateAsync_MapsTheNewTicket()
	{
		var result = await TestClient.ReadAsync((client, ct) => client.Tickets.CreateAsync(FullCreate, ct), CreatedJson);

		result!.Ticket!.Id.Should().Be("12345678");
		result.Message.Should().Be("Ticket has been created");
		result.AdditionalProperties.Keys.Should().Equal("status");
	}

	[Fact]
	public Task CreateAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((client, ct) => client.Tickets.CreateAsync(FullCreate, ct), "POST", "tickets");

	[Fact]
	public async Task Reads_AreAllowedWhenReadOnly()
	{
		(await ReadWhenReadOnlyAsync((client, ct) => client.Tickets.ListAsync(null, ct), ListJson)).Tickets.Should().HaveCount(2);
		(await ReadWhenReadOnlyAsync((client, ct) => client.Tickets.GetAsync("12345678", null, ct), NumericDetailsJson)).Ticket.Should().NotBeNull();
	}

	private static void ShouldBeTheNumericTicket(Ticket ticket)
	{
		ticket.Id.Should().Be("12345678");
		ticket.Subject.Should().Be("Example disk alert");
		ticket.Created.Should().Be(new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.Zero));
		// UK local summer time: 15:30 BST is 14:30 UTC.
		ticket.Updated.Should().Be(new DateTimeOffset(2026, 6, 2, 14, 30, 0, TimeSpan.Zero));
		ticket.Status.Should().Be(TicketStatus.Open);
		ticket.Subscribers.Should().Equal("ops@example.com", "noc@example.com");
		ticket.Awaiting.Should().BeTrue();
		ticket.Mine.Should().BeFalse();
		ticket.AdditionalProperties.Keys.Should().Equal("created");
		ticket.AdditionalProperties["created"].GetString().Should().Be("2026-06-01 10:00:00");
	}

	private static void ShouldBeTheCsTicket(Ticket ticket)
	{
		ticket.Id.Should().Be("CS1234567");
		ticket.Subject.Should().Be("Example power query");
		ticket.Created.Should().Be(new DateTimeOffset(2026, 1, 10, 9, 0, 0, TimeSpan.Zero));
		ticket.Updated.Should().BeNull();
		ticket.Status.Should().Be(TicketStatus.Closed);
		ticket.Subscribers.Should().BeEmpty();
		ticket.Awaiting.Should().BeFalse();
		ticket.Mine.Should().BeTrue();
		ticket.AdditionalProperties.Keys.Should().Equal("created");
	}
}

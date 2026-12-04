using Pulsant.Api.Models.Tickets;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

/// <summary><c>GET tickets/{id}</c>: a ticket and its events, in both the paged (numeric ID) and unpaged (CS) shapes.</summary>
public partial class TicketsTests
{
	// Invented events: one with a numeric ID written by a customer, one with a hexadecimal ID and no message by staff.
	private const string CustomerEventJson = """
		{"id":987654,"created":"2026-06-01 10:00:00","created-iso8601":"2026-06-01T10:00:00+01:00","message":"Disk 2 reports errors.","staff":null,"customer":"Example Customer","type":"Message"}
		""";

	private const string StaffEventJson = """
		{"id":"0123456789abcdef0123456789abcdef","created":"2026-01-11 12:00:00","created-iso8601":"2026-01-11T12:00:00+00:00","message":null,"staff":"Example Engineer","customer":null,"type":"Message"}
		""";

	private const string NumericDetailsJson = """{"results":1,"previousoffset":0,"nextoffset":2,"ticket":""" + NumericTicketJson + ""","events":[""" + CustomerEventJson + "]}";

	private const string CsDetailsJson = """{"ticket":""" + CsTicketJson + ""","events":[""" + StaffEventJson + "," + CustomerEventJson + "]}";

	[Fact]
	public async Task GetAsync_SendsTheOrderAndPaging()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Tickets.GetAsync("12345678", new TicketDetailsOptions { Order = TicketEventOrder.Newest, Limit = 1, Offset = 2 }, ct),
			NumericDetailsJson);

		call.ShouldBe(HttpMethod.Get, "/api/tickets/12345678", "?order=newest&limit=1&offset=2");
	}

	[Fact]
	public async Task GetAsync_SendsTheOldestOrderByItsWireName()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Tickets.GetAsync("12345678", new TicketDetailsOptions { Order = TicketEventOrder.Oldest }, ct),
			NumericDetailsJson);

		call.ShouldBe(HttpMethod.Get, "/api/tickets/12345678", "?order=oldest");
	}

	[Fact]
	public async Task GetAsync_CsTicket_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.GetAsync("CS1234567", null, ct), CsDetailsJson);

		call.ShouldBe(HttpMethod.Get, "/api/tickets/CS1234567");
	}

	[Fact]
	public async Task GetAsync_NumericTicket_MapsThePageTicketAndEveryEventField()
	{
		var details = await TestClient.ReadAsync((client, ct) => client.Tickets.GetAsync("12345678", null, ct), NumericDetailsJson);

		details.Results.Should().Be(1);
		details.PreviousOffset.Should().Be(0);
		details.NextOffset.Should().Be(2);
		ShouldBeTheNumericTicket(details.Ticket!);
		ShouldBeTheCustomerEvent(details.Events.Should().ContainSingle().Subject);
		details.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public async Task GetAsync_CsTicket_HasNoPagingFields()
	{
		var details = await TestClient.ReadAsync((client, ct) => client.Tickets.GetAsync("CS1234567", null, ct), CsDetailsJson);

		details.Results.Should().BeNull();
		details.PreviousOffset.Should().BeNull();
		details.NextOffset.Should().BeNull();
		ShouldBeTheCsTicket(details.Ticket!);
		details.Events.Should().HaveCount(2);
		ShouldBeTheStaffEvent(details.Events[0]);
		ShouldBeTheCustomerEvent(details.Events[1]);
		details.AdditionalProperties.Should().BeEmpty();
	}

	private static void ShouldBeTheCustomerEvent(TicketEvent ticketEvent)
	{
		ticketEvent.Id.Should().Be("987654");
		ticketEvent.Created.Should().Be(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.FromHours(1)));
		ticketEvent.Type.Should().Be("Message");
		ticketEvent.Message.Should().Be("Disk 2 reports errors.");
		ticketEvent.Staff.Should().BeNull();
		ticketEvent.Customer.Should().Be("Example Customer");
		ticketEvent.AdditionalProperties.Keys.Should().Equal("created");
		ticketEvent.AdditionalProperties["created"].GetString().Should().Be("2026-06-01 10:00:00");
	}

	private static void ShouldBeTheStaffEvent(TicketEvent ticketEvent)
	{
		ticketEvent.Id.Should().Be("0123456789abcdef0123456789abcdef");
		ticketEvent.Created.Should().Be(new DateTimeOffset(2026, 1, 11, 12, 0, 0, TimeSpan.Zero));
		ticketEvent.Type.Should().Be("Message");
		ticketEvent.Message.Should().BeNull();
		ticketEvent.Staff.Should().Be("Example Engineer");
		ticketEvent.Customer.Should().BeNull();
		ticketEvent.AdditionalProperties.Keys.Should().Equal("created");
	}
}

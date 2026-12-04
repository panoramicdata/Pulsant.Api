using Pulsant.Api.Models.Tickets;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

/// <summary>Replies and subscriber changes on an existing ticket.</summary>
public partial class TicketsTests
{
	// An address whose "+" and "@" must be escaped in a path segment.
	private const string Subscriber = "ops+alerts@example.com";

	private const string EscapedSubscriber = "ops%2Balerts%40example.com";

	// A backslash, then u002B: built in two parts so no tool turns the escape into a literal "+".
	private const string JsonEscapedPlus = "\\" + "u002B";

	// Invented: the live response to these writes has not been seen.
	private const string ChangedJson = """{"ticket":{"id":12345678,"status":"resolved"},"message":"Subscriber added","result":"ok"}""";

	private static TicketReplyRequest Reply => new() { Message = "Thanks, please go ahead." };

	private static TicketSubscriberRequest NewSubscriber => new() { Subscriber = Subscriber };

	[Fact]
	public async Task ReplyAsync_SendsPostWithTheMessage()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.ReplyAsync("12345678", Reply, ct), ChangedJson);

		call.ShouldBe(HttpMethod.Post, "/api/tickets/12345678", body: """{"message":"Thanks, please go ahead."}""");
	}

	[Fact]
	public async Task ReplyAsync_ToACsTicket_SendsItsId()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.ReplyAsync("CS1234567", Reply, ct), ChangedJson);

		call.ShouldBe(HttpMethod.Post, "/api/tickets/CS1234567", body: """{"message":"Thanks, please go ahead."}""");
	}

	[Fact]
	public async Task AddSubscriberAsync_SendsPostWithTheAddress()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.AddSubscriberAsync("12345678", NewSubscriber, ct), ChangedJson);

		// System.Text.Json's default encoder writes "+" as a JSON unicode escape (JsonEscapedPlus), which Pulsant's JSON reader decodes back.
		call.ShouldBe(HttpMethod.Post, "/api/tickets/12345678/subscribers", body: """{"subscriber":"ops""" + JsonEscapedPlus + """alerts@example.com"}""");
	}

	[Fact]
	public async Task RemoveSubscriberAsync_SendsDeleteWithTheEscapedAddress()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.RemoveSubscriberAsync("12345678", Subscriber, ct), ChangedJson);

		call.ShouldBe(HttpMethod.Delete, "/api/tickets/12345678/subscribers/" + EscapedSubscriber);
	}

	[Fact]
	public async Task RemoveSubscriberViaPostAsync_SendsPostToDelete()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Tickets.RemoveSubscriberViaPostAsync("12345678", Subscriber, ct), ChangedJson);

		call.ShouldBe(HttpMethod.Post, "/api/tickets/12345678/subscribers/" + EscapedSubscriber + "/delete");
	}

	[Fact]
	public async Task Writes_MapTheResult_KeepingTheRestAsAdditionalProperties()
	{
		var results = new[]
		{
			await TestClient.ReadAsync((client, ct) => client.Tickets.ReplyAsync("12345678", Reply, ct), ChangedJson),
			await TestClient.ReadAsync((client, ct) => client.Tickets.AddSubscriberAsync("12345678", NewSubscriber, ct), ChangedJson),
			await TestClient.ReadAsync((client, ct) => client.Tickets.RemoveSubscriberAsync("12345678", Subscriber, ct), ChangedJson),
			await TestClient.ReadAsync((client, ct) => client.Tickets.RemoveSubscriberViaPostAsync("12345678", Subscriber, ct), ChangedJson)
		};

		results.Should().AllSatisfy(result =>
		{
			result!.Ticket!.Id.Should().Be("12345678");
			result.Ticket.Status.Should().Be(TicketStatus.Resolved);
			result.Message.Should().Be("Subscriber added");
			result.AdditionalProperties.Keys.Should().Equal("result");
		});
	}

	[Fact]
	public Task ReplyAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((client, ct) => client.Tickets.ReplyAsync("12345678", Reply, ct), "POST", "tickets/12345678");

	[Fact]
	public Task AddSubscriberAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((client, ct) => client.Tickets.AddSubscriberAsync("12345678", NewSubscriber, ct), "POST", "tickets/12345678/subscribers");

	[Fact]
	public Task RemoveSubscriberAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync(
			(client, ct) => client.Tickets.RemoveSubscriberAsync("12345678", Subscriber, ct),
			"DELETE",
			"tickets/12345678/subscribers/" + EscapedSubscriber);

	[Fact]
	public Task RemoveSubscriberViaPostAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync(
			(client, ct) => client.Tickets.RemoveSubscriberViaPostAsync("12345678", Subscriber, ct),
			"POST",
			"tickets/12345678/subscribers/" + EscapedSubscriber + "/delete");
}

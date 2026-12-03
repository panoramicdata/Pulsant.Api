using System.Net;
using Pulsant.Api.Handlers;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

public class ReadOnlyHandlerTests
{
	private const string Base = "https://pulsant.test/api/";

	private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path)
	{
		using var harness = new HandlerHarness(new ReadOnlyHandler());
		harness.Stub.Enqueue(HttpStatusCode.OK);
		return await harness.SendAsync(method, Base + path);
	}

	[Theory]
	[InlineData("GET", "tickets?status=open")]
	[InlineData("GET", "services/5")]
	[InlineData("HEAD", "version")]
	public async Task Allows_Reads(string method, string path)
	{
		using var response = await SendAsync(new HttpMethod(method), path);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Theory]
	[InlineData("POST", "tickets")]
	[InlineData("POST", "tickets/5")]
	[InlineData("POST", "tickets/5/subscribers")]
	[InlineData("DELETE", "tickets/5/subscribers/a%40example.com")]
	[InlineData("POST", "tickets/5/subscribers/a%40example.com/delete")]
	[InlineData("PUT", "services/5")]
	[InlineData("POST", "services/5/edit")]
	[InlineData("PATCH", "services/5")]
	[InlineData("OPTIONS", "version")]
	public async Task Refuses_EverythingElse(string method, string path)
	{
		var act = () => SendAsync(new HttpMethod(method), path + "?apikey=secret");

		var thrown = await act.Should().ThrowAsync<PulsantReadOnlyException>();
		thrown.Which.Method.Should().Be(method);
		thrown.Which.Path.Should().Be(Base + path);
		thrown.Which.Message.Should().Be($"The Pulsant client is read-only and refused {method} {Base + path}.");
	}

	[Fact]
	public async Task Client_IsReadOnly_RefusesBeforeSending()
	{
		var stub = new StubHandler();
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);

		var act = () => client.For<IProbe>().PutAsync("services/5", new Dictionary<string, string?>(), TestContext.Current.CancellationToken);

		var thrown = await act.Should().ThrowAsync<PulsantReadOnlyException>();
		thrown.Which.Path.Should().Be("https://pulsant.test/api/services/5");
		stub.Calls.Should().BeEmpty();
	}

	[Fact]
	public async Task Client_IsReadOnly_StillReads()
	{
		var stub = TestClient.Stub("""{"id":1}""");
		using var client = TestClient.Create(stub, o => o.IsReadOnly = true);

		var read = await client.For<IProbe>().GetAsync("services/1", TestContext.Current.CancellationToken);

		read.Id.Should().Be(1);
		stub.Calls.Should().ContainSingle();
	}

	[Fact]
	public async Task Client_NotReadOnly_SendsWrites()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.OK);
		using var client = TestClient.Create(stub);

		await client.For<IProbe>().DeleteAsync("tickets/5/subscribers/a@example.com", TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.Method.Should().Be(HttpMethod.Delete);
	}
}

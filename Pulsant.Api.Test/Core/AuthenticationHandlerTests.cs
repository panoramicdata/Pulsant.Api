using System.Net;
using Pulsant.Api.Handlers;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

public class AuthenticationHandlerTests
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task RequiredHeaders_AreSentOnEveryRequest()
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.OK);
		stub.Enqueue(HttpStatusCode.OK);
		using var client = TestClient.Create(stub);

		await client.For<IProbe>().GetAsync("version", Ct);
		await client.For<IProbe>().PostAsync("tickets", new Dictionary<string, string?>(), Ct);

		stub.Calls.Select(c => c.Auth).Should().AllBe(TestClient.ApiKey);
		stub.Calls.Select(c => c.Accept).Should().AllBe("application/json");
		stub.Calls.Select(c => c.UserAgent).Should().AllBe(AuthenticationHandler.DefaultUserAgent);
	}

	[Fact]
	public async Task ApiKey_NeverTravelsInTheUrl()
	{
		var call = await TestClient.CaptureAsync((c, ct) => c.For<IProbe>().GetAsync("tickets?status=open", ct));

		call.Uri.ToString().Should().NotContain(TestClient.ApiKey).And.NotContain("apikey");
	}

	[Fact]
	public void DefaultUserAgent_NamesTheLibraryAndItsVersion()
		=> AuthenticationHandler.DefaultUserAgent.Should().MatchRegex(@"^Pulsant\.Api/\d+\.\d+\.\d+$");

	[Fact]
	public async Task UserAgent_CanBeReplaced()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create(stub, o => o.UserAgent = " MyApp/2.1 (ops) ");

		await client.For<IProbe>().GetAsync("version", Ct);

		stub.Calls.Should().ContainSingle().Which.UserAgent.Should().Be("MyApp/2.1 (ops)");
	}

	[Fact]
	public async Task ApiKey_IsTrimmed()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create(stub, o => o.ApiKey = "  spaced-key ");

		await client.For<IProbe>().GetAsync("version", Ct);

		stub.Calls.Should().ContainSingle().Which.Auth.Should().Be("spaced-key");
	}

	[Fact]
	public async Task CallerHeaders_AreReplaced_NotDuplicated()
	{
		var options = new PulsantClientOptions { ApiKey = "the-key" };
		using var harness = new HandlerHarness(new AuthenticationHandler(options));
		harness.Stub.Enqueue(HttpStatusCode.OK);
		using var request = new HttpRequestMessage(HttpMethod.Get, "https://pulsant.test/api/version");
		request.Headers.TryAddWithoutValidation("Auth", "stale-key");
		request.Headers.Accept.ParseAdd("application/xml");
		request.Headers.UserAgent.ParseAdd("Other/1.0");

		using var response = await harness.SendAsync(request);

		var call = harness.Stub.Calls.Should().ContainSingle().Subject;
		call.Auth.Should().Be("the-key");
		call.Accept.Should().Be("application/json");
		call.UserAgent.Should().Be(AuthenticationHandler.DefaultUserAgent);
	}
}

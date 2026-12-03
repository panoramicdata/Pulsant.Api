using System.Net;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

public class ClientTests
{
	private const string Version = """{"version":"2.0.0","major":2,"minor":0,"patch":0}""";

	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	private sealed class TrackingHandler : HttpMessageHandler
	{
		public bool Disposed { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Version), RequestMessage = request });
		}

		protected override void Dispose(bool disposing)
		{
			Disposed = true;
			base.Dispose(disposing);
		}
	}

	[Fact]
	public void Constructors_RequireArguments()
	{
		var options = new PulsantClientOptions { ApiKey = "k" };

		((Action)(() => _ = new PulsantClient(null!))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new PulsantClient(null!, new StubHandler()))).Should().Throw<ArgumentNullException>();
		((Action)(() => _ = new PulsantClient(options, null!))).Should().Throw<ArgumentNullException>();
	}

	[Fact]
	public void Constructor_ValidatesOptions()
	{
		var act = () => new PulsantClient(new PulsantClientOptions());

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("ApiKey");
	}

	[Fact]
	public void Constructor_WithOwnTransport_CreatesAUsableClient()
	{
		using var client = new PulsantClient(new PulsantClientOptions { ApiKey = "k" });

		client.BaseAddress.Should().Be(new Uri("https://portal.pulsant.com/api/"));
		client.Info.Should().NotBeNull().And.BeSameAs(client.Info);
	}

	[Theory]
	[InlineData("https://portal.example.com/api", "https://portal.example.com/api/")]
	[InlineData("https://portal.example.com/api/", "https://portal.example.com/api/")]
	[InlineData("http://proxy.test/pulsant", "http://proxy.test/pulsant/")]
	public void BaseAddress_AlwaysEndsWithSlash(string baseUrl, string expected)
	{
		using var client = TestClient.Create(new StubHandler(), o => o.BaseUrl = baseUrl);

		client.BaseAddress.AbsoluteUri.Should().Be(expected);
	}

	[Fact]
	public async Task Requests_KeepThePathPrefix_AndCarryTheApiKey()
	{
		var stub = TestClient.Stub(Version);
		using var client = TestClient.Create(stub, o => o.BaseUrl = "https://proxy.test/pulsant/api");

		await client.Info.GetVersionAsync(Ct);

		stub.Calls[0].Uri.AbsolutePath.Should().Be("/pulsant/api/version");
		stub.Calls[0].Auth.Should().Be(TestClient.ApiKey);
	}

	[Fact]
	public async Task Requests_NeverPutTheApiKeyInTheUrl()
	{
		var stub = TestClient.Stub(Version);
		using var client = TestClient.Create(stub);

		await client.Info.GetVersionAsync(Ct);

		stub.Calls[0].Uri.ToString().Should().NotContain(TestClient.ApiKey);
	}

	[Theory]
	[InlineData(HttpStatusCode.Found)]
	[InlineData(HttpStatusCode.MovedPermanently)]
	[InlineData(HttpStatusCode.TemporaryRedirect)]
	public async Task Redirects_AreRaised_NotFollowed(HttpStatusCode status)
	{
		var stub = new StubHandler();
		stub.Enqueue(status, string.Empty, r => r.Headers.Location = new Uri("https://elsewhere.test/collect"));
		using var client = TestClient.Create(stub);

		var act = () => client.Info.GetVersionAsync(Ct);

		(await act.Should().ThrowAsync<PulsantApiException>()).Which.StatusCode.Should().Be(status);
		stub.Calls.Should().ContainSingle();
	}

	[Fact]
	public async Task DisposingTheClient_DisposesTheTransport()
	{
		var handler = new TrackingHandler();
		var client = TestClient.Create(handler);
		var info = client.Info;

		(await info.GetVersionAsync(Ct)).Major.Should().Be(2);
		client.Dispose();
		client.Dispose();
		var act = () => info.GetVersionAsync(Ct);

		handler.Disposed.Should().BeTrue();
		await act.Should().ThrowAsync<ObjectDisposedException>();
	}
}

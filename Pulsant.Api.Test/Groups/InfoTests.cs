using System.Net;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

public class InfoTests
{
	// The documented example response (Show API Version).
	private const string VersionJson = """{"version":"2.0.0","major":2,"minor":0,"patch":0}""";

	[Fact]
	public async Task GetVersionAsync_GetsVersionAndReadsIt()
	{
		var stub = TestClient.Stub(VersionJson);
		using var client = TestClient.Create(stub);

		var version = await client.Info.GetVersionAsync(TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/version");
		version.Version.Should().Be("2.0.0");
		version.Major.Should().Be(2);
		version.Minor.Should().Be(0);
		version.Patch.Should().Be(0);
		version.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public async Task GetVersionAsync_ReadsNumbersSentAsText()
	{
		var version = await TestClient.ReadAsync((client, ct) => client.Info.GetVersionAsync(ct), """{"version":"2.1.3","major":"2","minor":"1","patch":"3","build":"x"}""");

		(version.Major, version.Minor, version.Patch).Should().Be((2, 1, 3));
		version.AdditionalProperties.Keys.Should().Equal("build");
	}

	[Fact]
	public async Task GetVersionAsync_IsAllowedWhenReadOnly()
		=> (await ReadWhenReadOnlyAsync((client, ct) => client.Info.GetVersionAsync(ct), VersionJson)).Major.Should().Be(2);

	[Fact]
	public Task GetVersionAsync_Error_RaisesPulsantApiException()
		=> TestClient.ShouldFailAsync(
			(client, ct) => client.Info.GetVersionAsync(ct),
			HttpStatusCode.BadRequest,
			string.Empty,
			"HTTP 400 (Bad Request)");
}

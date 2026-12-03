namespace Pulsant.Api.IntegrationTest.Info;

[Collection(PulsantTestGroup.Name)]
public class InfoIntegrationTests(PulsantFixture fixture)
{
	[Fact]
	public async Task GetVersionAsync_ReturnsVersion2()
	{
		var version = await fixture.Client.Info.GetVersionAsync(TestContext.Current.CancellationToken);

		version.Major.Should().Be(2);
		version.Version.Should().StartWith($"{version.Major}.{version.Minor}.{version.Patch}");
	}
}

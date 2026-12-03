namespace Pulsant.Api.IntegrationTest;

/// <summary>
/// Shares one <see cref="PulsantFixture"/> across every integration test class. Collections run one at a time
/// (<c>xunit.runner.json</c>), so the description round trip never races a read.
/// </summary>
[CollectionDefinition(Name)]
public sealed class PulsantTestGroup : ICollectionFixture<PulsantFixture>
{
	internal const string Name = "Pulsant";
}

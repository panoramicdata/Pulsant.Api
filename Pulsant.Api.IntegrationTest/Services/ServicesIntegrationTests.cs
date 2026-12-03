using Pulsant.Api.Models.Services;

namespace Pulsant.Api.IntegrationTest.Services;

[Collection(PulsantTestGroup.Name)]
public class ServicesIntegrationTests(PulsantFixture fixture)
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task ListAsync_ReturnsServicesAndHonoursTheLimit()
	{
		var page = await fixture.Client.Services.ListAsync(new ServiceListOptions { Limit = 1 }, Ct);

		page.Results.Should().Be(page.Services.Count).And.BeLessThanOrEqualTo(1);
		page.Services.Should().AllSatisfy(s =>
		{
			s.Id.Should().BePositive();
			s.Type.Should().NotBeNullOrEmpty();
		});
	}

	[Fact]
	public async Task ListAsync_FiltersByType()
	{
		var first = (await fixture.Client.Services.ListAsync(new ServiceListOptions { Limit = 1 }, Ct)).Services.Should().ContainSingle().Subject;

		var page = await fixture.Client.Services.ListAsync(new ServiceListOptions { Types = [first.Type!] }, Ct);

		page.Services.Should().NotBeEmpty().And.AllSatisfy(s => s.Type.Should().Be(first.Type));
	}

	[Fact]
	public async Task GetAsync_ReturnsTheService()
	{
		var first = (await fixture.Client.Services.ListAsync(new ServiceListOptions { Limit = 1 }, Ct)).Services.Should().ContainSingle().Subject;

		var details = await fixture.Client.Services.GetAsync(first.Id, Ct);

		details.Service!.Id.Should().Be(first.Id);
		details.Message.Should().NotBeNull();
	}

	[Fact]
	public async Task GetAsync_UnknownService_Raises404()
	{
		var act = () => fixture.Client.Services.GetAsync(0, Ct);

		(await act.Should().ThrowAsync<PulsantApiException>()).Which.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
	}

	/// <summary>The one live write: sets a marked description with PUT, restores the original with the POST alias.</summary>
	[Fact]
	public async Task UpdateDescription_RoundTrip_RestoresTheOriginal()
	{
		using var client = new PulsantClient(fixture.CreateOptions(o => o.IsReadOnly = false));
		var target = (await client.Services.ListAsync(new ServiceListOptions { Limit = 500 }, Ct)).Services
			.First(s => s.CanEdit == true && !string.IsNullOrWhiteSpace(s.Description));
		var original = target.Description!;
		var marker = $"Pulsant.Api integration test {Guid.NewGuid():N}"[..40];
		try
		{
			var edited = await client.Services.UpdateDescriptionAsync(target.Id, new() { Description = marker }, Ct);
			edited!.Service!.Description.Should().Be(marker);
			(await client.Services.GetAsync(target.Id, Ct)).Service!.Description.Should().Be(marker);

			var restored = await client.Services.UpdateDescriptionViaPostAsync(target.Id, new() { Description = original }, Ct);
			restored!.Service!.Description.Should().Be(original);
		}
		finally
		{
			if ((await client.Services.GetAsync(target.Id, Ct)).Service!.Description != original)
			{
				await client.Services.UpdateDescriptionAsync(target.Id, new() { Description = original }, Ct);
			}
		}

		(await client.Services.GetAsync(target.Id, Ct)).Service!.Description.Should().Be(original);
	}
}

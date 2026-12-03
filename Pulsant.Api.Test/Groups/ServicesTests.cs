using System.Net;
using System.Text.Json;
using Pulsant.Api.Models.Services;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Groups;

public class ServicesTests
{
	// Invented values in the shape the live API returns.
	private const string ServiceJson = """
		{"id":1000001,"type":"crossconnect","title":"Example cross connect","description":"Primary uplink","solution":"Example Solution","state":"live","canview":true,"canedit":true}
		""";

	private const string ListJson = """{"results":1,"previousoffset":null,"nextoffset":1,"services":[""" + ServiceJson + "]}";

	private const string DetailsJson = """{"service":""" + ServiceJson + ""","message":"This service type has no extra details to display","details":[]}""";

	private const string EditedJson = """{"message":"Service description has been edited","service":""" + ServiceJson + "}";

	private static ServiceDescriptionRequest Description => new() { Description = "Primary uplink" };

	[Fact]
	public async Task ListAsync_SendsTheFiltersAndPaging()
	{
		var call = await TestClient.CaptureAsync(
			(client, ct) => client.Services.ListAsync(new ServiceListOptions { Types = ["crossconnect", "cl_colo"], Search = "uplink", Limit = 10, Offset = 20 }, ct),
			ListJson);

		call.ShouldBe(HttpMethod.Get, "/api/services", "?type=crossconnect%2Ccl_colo&search=uplink&limit=10&offset=20");
	}

	[Fact]
	public async Task ListAsync_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Services.ListAsync(null, ct), ListJson);

		call.ShouldBe(HttpMethod.Get, "/api/services");
	}

	[Fact]
	public async Task ListAsync_MapsThePageAndEveryServiceField()
	{
		var page = await TestClient.ReadAsync((client, ct) => client.Services.ListAsync(null, ct), ListJson);

		page.Results.Should().Be(1);
		page.PreviousOffset.Should().BeNull();
		page.NextOffset.Should().Be(1);
		ShouldBeTheService(page.Services.Should().ContainSingle().Subject);
		page.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public async Task GetAsync_SendsGet_AndMapsTheDetails()
	{
		var stub = TestClient.Stub(DetailsJson);
		using var client = TestClient.Create(stub);

		var details = await client.Services.GetAsync(1000001, TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/services/1000001");
		ShouldBeTheService(details.Service!);
		details.Message.Should().Be("This service type has no extra details to display");
		details.Details.Should().BeEmpty();
		details.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public async Task GetAsync_KeepsDetailsAsJson()
	{
		var details = await TestClient.ReadAsync(
			(client, ct) => client.Services.GetAsync(1, ct),
			"""{"service":null,"message":null,"details":[{"port":"1/1"},"text"]}""");

		details.Service.Should().BeNull();
		details.Details.Select(d => d.ValueKind).Should().Equal(JsonValueKind.Object, JsonValueKind.String);
		details.Details[0].GetProperty("port").GetString().Should().Be("1/1");
	}

	[Fact]
	public async Task UpdateDescriptionAsync_SendsPutWithTheDescription()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Services.UpdateDescriptionAsync(1000001, Description, ct), EditedJson);

		call.ShouldBe(HttpMethod.Put, "/api/services/1000001", body: """{"description":"Primary uplink"}""");
	}

	[Fact]
	public async Task UpdateDescriptionViaPostAsync_SendsPostToEdit()
	{
		var call = await TestClient.CaptureAsync((client, ct) => client.Services.UpdateDescriptionViaPostAsync(1000001, Description, ct), EditedJson);

		call.ShouldBe(HttpMethod.Post, "/api/services/1000001/edit", body: """{"description":"Primary uplink"}""");
	}

	[Fact]
	public async Task UpdateDescriptionAsync_MapsTheResult()
	{
		var result = await TestClient.ReadAsync((client, ct) => client.Services.UpdateDescriptionAsync(1000001, Description, ct), EditedJson);

		result!.Message.Should().Be("Service description has been edited");
		ShouldBeTheService(result.Service!);
		result.AdditionalProperties.Should().BeEmpty();
	}

	[Fact]
	public Task UpdateDescriptionAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((client, ct) => client.Services.UpdateDescriptionAsync(5, Description, ct), "PUT", "services/5");

	[Fact]
	public Task UpdateDescriptionViaPostAsync_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync((client, ct) => client.Services.UpdateDescriptionViaPostAsync(5, Description, ct), "POST", "services/5/edit");

	[Fact]
	public async Task Reads_AreAllowedWhenReadOnly()
	{
		(await ReadWhenReadOnlyAsync((client, ct) => client.Services.ListAsync(null, ct), ListJson)).Services.Should().ContainSingle();
		(await ReadWhenReadOnlyAsync((client, ct) => client.Services.GetAsync(1000001, ct), DetailsJson)).Service.Should().NotBeNull();
	}

	[Fact]
	public Task ListAsync_BadFilter_RaisesTheError()
		=> TestClient.ShouldFailAsync(
			(client, ct) => client.Services.ListAsync(new ServiceListOptions { Limit = 0 }, ct),
			HttpStatusCode.BadRequest,
			"""{"error":"Limit is set too low"}""",
			"Limit is set too low");

	[Fact]
	public Task GetAsync_UnknownService_RaisesTheError()
		=> TestClient.ShouldFailAsync(
			(client, ct) => client.Services.GetAsync(0, ct),
			HttpStatusCode.NotFound,
			"""{"error":"Service with given ID does not exist or you are not permitted to view"}""",
			"Service with given ID does not exist or you are not permitted to view");

	[Fact]
	public Task UpdateDescriptionAsync_NotPermitted_RaisesTheError()
		=> TestClient.ShouldFailAsync(
			(client, ct) => client.Services.UpdateDescriptionAsync(1000001, Description, ct),
			HttpStatusCode.Forbidden,
			"""{"error":"You are not permitted to edit this service"}""",
			"You are not permitted to edit this service");

	private static void ShouldBeTheService(Service service)
	{
		service.Id.Should().Be(1000001);
		service.Type.Should().Be("crossconnect");
		service.Title.Should().Be("Example cross connect");
		service.Description.Should().Be("Primary uplink");
		service.Solution.Should().Be("Example Solution");
		service.State.Should().Be("live");
		service.CanView.Should().BeTrue();
		service.CanEdit.Should().BeTrue();
		service.AdditionalProperties.Should().BeEmpty();
	}
}

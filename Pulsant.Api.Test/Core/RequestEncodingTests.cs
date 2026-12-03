using Refit;
using System.Text.Json.Serialization;
using Pulsant.Api.Models;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

/// <summary>Pins how Refit and the Pulsant serializer encode paths, query strings and request bodies.</summary>
public class RequestEncodingTests
{
	public interface IProbeApi
	{
		[Get("probes")]
		Task<ProbePage> ListAsync([Query] ProbeListOptions? options, CancellationToken cancellationToken);

		[Get("probes/{id}/members/{member}")]
		Task<ProbeObject> GetAsync(long id, string member, CancellationToken cancellationToken);

		[Post("probes")]
		Task CreateAsync([Body] ProbeCreateRequest request, CancellationToken cancellationToken);

		[Get("probes/export")]
		Task<string> ExportAsync(CancellationToken cancellationToken);
	}

	public enum ProbeOrder
	{
		Unknown,

		[JsonStringEnumMemberName("created")]
		Created,

		[JsonStringEnumMemberName("updated")]
		Updated
	}

	public sealed class ProbeListOptions : PageOptions
	{
		[AliasAs("status")]
		public IReadOnlyList<string>? Statuses { get; set; }

		[AliasAs("search")]
		public string? Search { get; set; }

		[AliasAs("order")]
		public ProbeOrder? Order { get; set; }

		[AliasAs("since")]
		public DateTimeOffset? Since { get; set; }

		[AliasAs("open")]
		public bool? Open { get; set; }
	}

	public sealed class ProbePage : PulsantPage
	{
		public IReadOnlyList<ProbeObject> Probes { get; init; } = [];
	}

	public sealed class ProbeCreateRequest
	{
		public required string Subject { get; init; }

		public long? ServiceId { get; init; }

		public string? Email { get; init; }
	}

	private static (IProbeApi Probe, StubHandler Stub, PulsantClient Client) Create(string response = """{"results":0,"probes":[]}""")
	{
		var stub = TestClient.Stub(response);
		var client = TestClient.Create(stub);
		return (client.For<IProbeApi>(), stub, client);
	}

	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	[Fact]
	public async Task ListOptions_AreFlattenedIntoTheQuery_WithCommaSeparatedLists()
	{
		var (probe, stub, client) = Create();
		using (client)
		{
			await probe.ListAsync(
				new ProbeListOptions
				{
					Limit = 10,
					Offset = 20,
					Statuses = ["open", "resolved"],
					Search = "disk & power",
					Order = ProbeOrder.Updated,
					Since = new DateTimeOffset(2026, 1, 2, 4, 4, 5, TimeSpan.FromHours(1)),
					Open = false
				},
				Ct);
		}

		Uri.UnescapeDataString(stub.Calls[0].Uri.Query).Should().Be(
			"?status=open,resolved&search=disk & power&order=updated&since=2026-01-02T03:04:05Z&open=false&limit=10&offset=20");
		stub.Calls[0].Uri.Query.Should().Contain("search=disk%20%26%20power");
	}

	[Fact]
	public async Task NullListOptions_SendNoQuery()
	{
		var (probe, stub, client) = Create();
		using (client)
		{
			await probe.ListAsync(null, Ct);
		}

		stub.Calls[0].ShouldBe(HttpMethod.Get, "/api/probes");
	}

	[Theory]
	[InlineData("ops@example.com", "/api/probes/7/members/ops%40example.com")]
	[InlineData("first+tag@example.com", "/api/probes/7/members/first%2Btag%40example.com")]
	[InlineData("a/b c", "/api/probes/7/members/a%2Fb%20c")]
	public async Task PathValues_AreOneEscapedSegment(string member, string path)
	{
		var (probe, stub, client) = Create("{}");
		using (client)
		{
			await probe.GetAsync(7, member, Ct);
		}

		stub.Calls[0].Uri.AbsolutePath.Should().Be(path);
	}

	[Fact]
	public async Task Body_IsSentAsJson_WithLowerCaseNames_OmittingNulls()
	{
		var (probe, stub, client) = Create("{}");
		using (client)
		{
			await probe.CreateAsync(new ProbeCreateRequest { Subject = "Disk alert", ServiceId = 42 }, Ct);
		}

		stub.Calls[0].ShouldBe(HttpMethod.Post, "/api/probes", body: """{"subject":"Disk alert","serviceid":42}""");
	}

	[Fact]
	public async Task TextResponse_IsReturnedAsIs()
	{
		var (probe, _, client) = Create("plain text");
		using (client)
		{
			(await probe.ExportAsync(Ct)).Should().Be("plain text");
		}
	}

	[Fact]
	public async Task PageResponse_ReadsThePagingFields()
	{
		var (probe, _, client) = Create("""{"results":2,"previousoffset":10,"nextoffset":null,"probes":[{"id":1},{"id":2}]}""");
		using (client)
		{
			var page = await probe.ListAsync(null, Ct);

			page.Results.Should().Be(2);
			page.PreviousOffset.Should().Be(10);
			page.NextOffset.Should().BeNull();
			page.Probes.Select(p => p.Id).Should().Equal(1, 2);
		}
	}
}

using Refit;
using System.Net;
using System.Reflection;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

/// <summary>
/// A write may be answered with <c>202 Accepted</c> or <c>204 No Content</c> and no body, which Refit reads as
/// <see langword="null"/>. Every write that returns a model therefore returns a nullable model, and these tests pin that
/// each one hands back <see langword="null"/> rather than failing.
/// </summary>
public class EmptyBodyTests
{
	private static readonly Dictionary<string, Func<PulsantClient, CancellationToken, Task<object?>>> Writes = new()
	{
		["IServices.UpdateDescriptionAsync"] = async (c, ct) => await c.Services.UpdateDescriptionAsync(1, new() { Description = "x" }, ct),
		["IServices.UpdateDescriptionViaPostAsync"] = async (c, ct) => await c.Services.UpdateDescriptionViaPostAsync(1, new() { Description = "x" }, ct)
	};

	public static TheoryData<string> WriteNames => [.. Writes.Keys];

	[Theory]
	[MemberData(nameof(WriteNames))]
	public async Task Write_AnsweredWithoutABody_ReturnsNull(string method)
	{
		foreach (var status in new[] { HttpStatusCode.Accepted, HttpStatusCode.NoContent })
		{
			var stub = new StubHandler();
			stub.Enqueue(status, string.Empty);
			using var client = TestClient.Create(stub);

			(await Writes[method](client, TestContext.Current.CancellationToken)).Should().BeNull("{0} answered {1} without a body", method, status);
		}
	}

	[Fact]
	public void EveryWriteReturningAModel_IsNullable_AndPinnedHere()
	{
		var context = new NullabilityInfoContext();
		var writes = typeof(PulsantClient).Assembly.GetExportedTypes()
			.Where(t => t.IsInterface && t.Namespace == "Pulsant.Api.Interfaces")
			.SelectMany(t => t.GetMethods().Select(m => (Name: $"{t.Name}.{m.Name}", Method: m)))
			.Where(o => o.Method.GetCustomAttribute<HttpMethodAttribute>()!.Method != HttpMethod.Get && o.Method.ReturnType.IsGenericType)
			.ToList();

		writes.Where(o => context.Create(o.Method.ReturnParameter).GenericTypeArguments[0].ReadState != NullabilityState.Nullable)
			.Select(o => o.Name)
			.Should().BeEmpty("a write may be answered without a body");
		writes.Select(o => o.Name).Should().BeEquivalentTo(Writes.Keys);
	}
}

namespace Pulsant.Api.Test.Support;

/// <summary>Assertions on a request recorded by <see cref="StubHandler"/>, shared by every endpoint group's tests.</summary>
internal static class RecordedCallAssertions
{
	/// <summary>The query string of a request that sends no parameters.</summary>
	public const string NoQuery = "";

	/// <summary>Asserts the method, escaped path, query and body of a recorded request.</summary>
	public static void ShouldMatch(this RecordedCall call, HttpMethod method, string path, string query, string? body)
	{
		call.Method.Should().Be(method);
		call.Uri.AbsolutePath.Should().Be(path);
		call.Uri.Query.Should().Be(query);
		call.Body.Should().Be(body);
	}

	/// <summary>
	/// Asserts the method, escaped path (including the <c>/api/</c> prefix), query (with its leading <c>?</c>, or empty) and
	/// body of a recorded request, and that it carried the API key, <c>Accept: application/json</c> and a
	/// <c>User-Agent</c>. A body must be sent as <c>application/json</c>.
	/// </summary>
	public static void ShouldBe(this RecordedCall call, HttpMethod method, string path, string query = NoQuery, string? body = null)
	{
		call.ShouldMatch(method, path, query, body);
		call.Auth.Should().Be(TestClient.ApiKey);
		call.Accept.Should().Be("application/json");
		call.UserAgent.Should().StartWith("Pulsant.Api/");
		if (body is not null)
		{
			call.ContentType.Should().Be("application/json");
		}
	}
}

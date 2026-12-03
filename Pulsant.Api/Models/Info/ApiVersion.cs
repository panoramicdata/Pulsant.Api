using System.Text.Json.Serialization;

namespace Pulsant.Api.Models.Info;

/// <summary>The version of the Pulsant Customer API (<c>GET version</c>).</summary>
public sealed class ApiVersion : PulsantObject
{
	/// <summary>The full version, such as <c>2.0.0</c> (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The major version (<c>major</c>).</summary>
	[JsonPropertyName("major")]
	public int Major { get; init; }

	/// <summary>The minor version (<c>minor</c>).</summary>
	[JsonPropertyName("minor")]
	public int Minor { get; init; }

	/// <summary>The patch version (<c>patch</c>).</summary>
	[JsonPropertyName("patch")]
	public int Patch { get; init; }
}

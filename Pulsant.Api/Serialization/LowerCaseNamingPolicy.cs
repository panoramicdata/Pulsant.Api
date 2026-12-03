using System.Text.Json;

namespace Pulsant.Api.Serialization;

/// <summary>Pulsant's field naming: the property name in lower case, with no separators (<c>ServiceId</c> is <c>serviceid</c>).</summary>
internal sealed class LowerCaseNamingPolicy : JsonNamingPolicy
{
	/// <inheritdoc />
	public override string ConvertName(string name) => name.ToLowerInvariant();
}

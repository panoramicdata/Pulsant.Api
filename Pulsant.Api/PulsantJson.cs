using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Pulsant.Api.Serialization;

namespace Pulsant.Api;

/// <summary>Shared <see cref="JsonSerializerOptions"/> for Pulsant payloads.</summary>
/// <remarks>
/// Pulsant names fields in lower case with no separators (<c>previousoffset</c>, <c>serviceid</c>), so property names not
/// given by <see cref="JsonPropertyNameAttribute"/> are written in lower case and read case-insensitively. Values are read
/// tolerantly: booleans as <c>true</c>, <c>1</c> or <c>"yes"</c>, numbers as strings (sometimes empty), timestamps as
/// ISO 8601 or epoch seconds, and unrecognised enum names as the enum's default (<c>Unknown</c>). A JSON <c>null</c> for
/// a collection property keeps the property's initial value (typically <c>[]</c>).
/// </remarks>
public static class PulsantJson
{
	/// <summary>
	/// The options used by <see cref="PulsantClient"/>. They are read-only: copy them
	/// (<c>new JsonSerializerOptions(PulsantJson.Options)</c>) to customise.
	/// </summary>
	public static JsonSerializerOptions Options { get; } = Create();

	private static JsonSerializerOptions Create()
	{
		var options = new JsonSerializerOptions
		{
			PropertyNamingPolicy = new LowerCaseNamingPolicy(),
			PropertyNameCaseInsensitive = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
			TypeInfoResolver = new DefaultJsonTypeInfoResolver
			{
				Modifiers = { CollectionDefaults.KeepOnNull }
			},
		};
		options.Converters.Add(new TolerantBooleanConverter());
		options.Converters.Add(new TolerantNullableBooleanConverter());
		options.Converters.Add(new TolerantStringConverter());
		options.Converters.Add(new TolerantInt32Converter());
		options.Converters.Add(new TolerantNullableInt32Converter());
		options.Converters.Add(new TolerantInt64Converter());
		options.Converters.Add(new TolerantNullableInt64Converter());
		options.Converters.Add(new TolerantDoubleConverter());
		options.Converters.Add(new TolerantNullableDoubleConverter());
		options.Converters.Add(new TolerantDateTimeOffsetConverter());
		options.Converters.Add(new TolerantEnumConverterFactory());
		// Shared and static: lock it so no caller can change serialization for every client.
		options.MakeReadOnly();
		return options;
	}
}

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pulsant.Api.Serialization;

/// <summary>
/// Reads Pulsant's offset-less timestamps (<c>2026-06-01 10:00:00</c>), which are UK local time (Europe/London: GMT in
/// winter, BST in summer), as the right instant. Text with an offset, epoch seconds, <c>null</c> and empty strings are read
/// as <see cref="TolerantDateTimeOffsetConverter"/> reads them. In the repeated hour when the clocks go back, the earlier
/// (BST) instant is chosen; a time skipped when they go forward is read as GMT. Apply it with
/// <c>[JsonConverter(typeof(UkLocalDateTimeOffsetConverter))]</c> to a property that has no ISO 8601 twin.
/// </summary>
internal sealed class UkLocalDateTimeOffsetConverter : JsonConverter<DateTimeOffset?>
{
	private static readonly TolerantDateTimeOffsetConverter Tolerant = new();

	/// <summary>The UK time zone, by its IANA ID (available on Windows through ICU as well as on Linux and macOS).</summary>
	internal static TimeZoneInfo UkTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	/// <inheritdoc />
	public override bool HandleNull => true;

	/// <inheritdoc />
	public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.String
			&& reader.GetString()!.Trim() is { Length: > 0 } text
			&& DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var local)
			&& local.Kind == DateTimeKind.Unspecified
			&& !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
		{
			return FromUkLocal(local);
		}

		return Tolerant.Read(ref reader, typeToConvert, options);
	}

	/// <inheritdoc />
	public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
		=> Tolerant.Write(writer, value, options);

	/// <summary>The instant of a UK wall-clock time.</summary>
	internal static DateTimeOffset FromUkLocal(DateTime local)
	{
		var offset = UkTimeZone.IsAmbiguousTime(local)
			? UkTimeZone.GetAmbiguousTimeOffsets(local).Max()
			: UkTimeZone.IsInvalidTime(local) ? UkTimeZone.BaseUtcOffset : UkTimeZone.GetUtcOffset(local);
		return new DateTimeOffset(local, offset);
	}
}

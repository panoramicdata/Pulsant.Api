using System.Text.Json;
using System.Text.Json.Serialization;
using Pulsant.Api.Serialization;
using Pulsant.Api.Test.Support;

namespace Pulsant.Api.Test.Core;

public class UkLocalDateTimeOffsetConverterTests
{
	private static readonly UkLocalDateTimeOffsetConverter Converter = new();

	[Theory]
	[InlineData("\"2026-01-15 09:30:00\"", "2026-01-15T09:30:00+00:00")]
	[InlineData("\"2026-07-15 09:30:00\"", "2026-07-15T09:30:00+01:00")]
	[InlineData("\" 2026-07-15T09:30:00 \"", "2026-07-15T09:30:00+01:00")]
	[InlineData("\"2026-10-25 01:30:00\"", "2026-10-25T01:30:00+01:00")]
	[InlineData("\"2026-03-29 01:30:00\"", "2026-03-29T01:30:00+00:00")]
	[InlineData("\"2026-07-15T09:30:00+02:00\"", "2026-07-15T07:30:00+00:00")]
	[InlineData("\"2026-07-15T09:30:00Z\"", "2026-07-15T09:30:00+00:00")]
	[InlineData("1767225600", "2026-01-01T00:00:00+00:00")]
	[InlineData("\"1767225600\"", "2026-01-01T00:00:00+00:00")]
	public void Read_TreatsOffsetlessTextAsUkLocalTime(string json, string expected)
		=> Json.Read(Converter, json).Should().Be(DateTimeOffset.Parse(expected, System.Globalization.CultureInfo.InvariantCulture));

	[Theory]
	[InlineData("null")]
	[InlineData("\"\"")]
	[InlineData("\"  \"")]
	[InlineData("0")]
	public void Read_EmptyValuesAreNull(string json)
		=> Json.Read(Converter, json).Should().BeNull();

	[Fact]
	public void Read_UnreadableText_Throws()
	{
		var act = () => Json.Read(Converter, "\"not a date\"");

		act.Should().Throw<JsonException>();
	}

	[Fact]
	public void Write_IsUtcIso()
	{
		Json.Write<DateTimeOffset?>(Converter, new DateTimeOffset(2026, 7, 15, 9, 30, 0, TimeSpan.FromHours(1))).Should().Be("\"2026-07-15T08:30:00Z\"");
		Json.Write<DateTimeOffset?>(Converter, null).Should().Be("null");
	}

	[Theory]
	[InlineData(typeof(TimeZoneNotFoundException))]
	[InlineData(typeof(InvalidTimeZoneException))]
	public void LoadUkTimeZone_WithoutTimeZoneData_FallsBackToTheBuiltInRule(Type exceptionType)
	{
		var zone = UkLocalDateTimeOffsetConverter.LoadUkTimeZone(_ => throw (Exception)Activator.CreateInstance(exceptionType)!);

		zone.DisplayName.Should().Be("UK");
	}

	[Fact]
	public void LoadUkTimeZone_UsesTheSystemZoneWhenThereIsOne()
		=> UkLocalDateTimeOffsetConverter.LoadUkTimeZone(TimeZoneInfo.FindSystemTimeZoneById).DisplayName.Should().NotBe("UK");

	[Fact]
	public void BuiltInUkTimeZone_AgreesWithTheSystemZone_EveryHourOfTwoYears()
	{
		var builtIn = UkLocalDateTimeOffsetConverter.BuiltInUkTimeZone();
		var system = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

		var mismatches = Enumerable.Range(0, 2 * 366 * 24)
			.Select(h => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddHours(h))
			.Where(utc => builtIn.GetUtcOffset(utc) != system.GetUtcOffset(utc))
			.ToList();

		mismatches.Should().BeEmpty();
	}

	private sealed class Stamped
	{
		[JsonConverter(typeof(UkLocalDateTimeOffsetConverter))]
		public DateTimeOffset? Updated { get; init; }
	}

	[Fact]
	public void AppliedByAttribute_ReadsAModelProperty()
		=> JsonSerializer.Deserialize<Stamped>("""{"updated":"2026-08-01 12:00:00"}""", PulsantJson.Options)!.Updated
			.Should().Be(new DateTimeOffset(2026, 8, 1, 11, 0, 0, TimeSpan.Zero));
}

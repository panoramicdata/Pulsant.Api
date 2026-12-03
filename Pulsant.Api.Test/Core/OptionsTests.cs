namespace Pulsant.Api.Test.Core;

public class OptionsTests
{
	private const string Thumbprint = "AB:CD:EF:01:23:45:67:89:ab:cd:ef:01:23:45:67:89:AB:CD:EF:01:23:45:67:89:AB:CD:EF:01:23:45:67:89";

	private static PulsantClientOptions Valid(Action<PulsantClientOptions>? tweak = null)
	{
		var options = new PulsantClientOptions { ApiKey = "key" };
		tweak?.Invoke(options);
		return options;
	}

	public static TheoryData<string, Action<PulsantClientOptions>> InvalidOptions => new()
	{
		{ "BaseUrl", o => o.BaseUrl = "" },
		{ "BaseUrl", o => o.BaseUrl = null! },
		{ "BaseUrl", o => o.BaseUrl = "pulsant.test/x" },
		{ "BaseUrl", o => o.BaseUrl = "/relative/path" },
		{ "BaseUrl", o => o.BaseUrl = "ftp://pulsant.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://user:secret@pulsant.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://pulsant.test/?apikey=x" },
		{ "BaseUrl", o => o.BaseUrl = "https://pulsant.test/#top" },
		{ "ApiKey", o => o.ApiKey = null },
		{ "ApiKey", o => o.ApiKey = " " },
		{ "ApiKey", o => o.ApiKey = "key\r\nX-Injected: 1" },
		{ "UserAgent", o => o.UserAgent = "agent\n" },
		{ "thumbprint", o => o.TrustedServerCertificateThumbprint = "ABCD" },
		{ "MaxRetries", o => o.MaxRetries = -1 },
		{ "Timeout", o => o.Timeout = TimeSpan.Zero },
		{ "Timeout", o => o.Timeout = TimeSpan.MaxValue },
		{ "RetryBaseDelay", o => o.RetryBaseDelay = TimeSpan.FromTicks(-1) },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.Zero },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.FromDays(30) }
	};

	[Theory]
	[MemberData(nameof(InvalidOptions))]
	public void Validate_RejectsInvalidOptions(string parameter, Action<PulsantClientOptions> tweak)
	{
		var options = Valid(tweak);

		var act = options.Validate;

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be(parameter);
	}

	public static TheoryData<Action<PulsantClientOptions>> ValidOptions => new()
	{
		o => { },
		o => o.BaseUrl = "http://pulsant.test/prefix/",
		o => o.BaseUrl = "https://pulsant.test",
		o => o.UserAgent = " ",
		o => o.UserAgent = "MyApp/1.0",
		o => o.TrustedServerCertificateThumbprint = Thumbprint,
		o => o.TrustedServerCertificateThumbprint = " ",
		o => (o.MaxRetries, o.RetryBaseDelay) = (0, TimeSpan.Zero),
		o => (o.Timeout, o.MaxRetryDelay) = (TimeSpan.FromMilliseconds(int.MaxValue), TimeSpan.FromMilliseconds(int.MaxValue))
	};

	[Theory]
	[MemberData(nameof(ValidOptions))]
	public void Validate_AcceptsValidOptions(Action<PulsantClientOptions> tweak)
	{
		var act = Valid(tweak).Validate;

		act.Should().NotThrow();
	}

	[Fact]
	public void Defaults_AreDocumentedValues()
	{
		var options = new PulsantClientOptions();

		options.BaseUrl.Should().Be("https://portal.pulsant.com/api/").And.Be(PulsantClientOptions.DefaultBaseUrl);
		options.ApiKey.Should().BeNull();
		options.UserAgent.Should().BeNull();
		options.Timeout.Should().Be(TimeSpan.FromSeconds(100));
		options.MaxRetries.Should().Be(3);
		options.RetryBaseDelay.Should().Be(TimeSpan.FromSeconds(1));
		options.MaxRetryDelay.Should().Be(TimeSpan.FromSeconds(60));
		options.IsReadOnly.Should().BeFalse();
		options.Logger.Should().BeNull();
		options.TrustedServerCertificateThumbprint.Should().BeNull();
		options.ServerCertificateValidationCallback.Should().BeNull();
	}

	[Fact]
	public void ToString_MasksTheApiKey()
		=> new PulsantClientOptions { BaseUrl = "https://pulsant.test", ApiKey = "the-key", IsReadOnly = true }
			.ToString().Should().Be("PulsantClientOptions { BaseUrl = https://pulsant.test, ApiKey = ***, IsReadOnly = True }");

	[Fact]
	public void ToString_ShowsAMissingKeyAsNone()
		=> new PulsantClientOptions { BaseUrl = null! }.ToString()
			.Should().Be("PulsantClientOptions { BaseUrl = , ApiKey = (none), IsReadOnly = False }");

	[Theory]
	[InlineData("https://user:secret@pulsant.test/x?y=1", "https://***@pulsant.test/x?y=1")]
	[InlineData("https://user:p@ss@pulsant.test", "https://***@pulsant.test")]
	[InlineData("https://pulsant.test/a@b", "https://pulsant.test/a@b")]
	[InlineData("https://pulsant.test", "https://pulsant.test")]
	[InlineData("not a url@all", "not a url@all")]
	public void ToString_MasksCredentialsInBaseUrl(string baseUrl, string shown)
	{
		var text = new PulsantClientOptions { BaseUrl = baseUrl }.ToString();

		text.Should().StartWith($"PulsantClientOptions {{ BaseUrl = {shown}, ");
		text.Should().NotContain("secret").And.NotContain("p@ss");
	}
}

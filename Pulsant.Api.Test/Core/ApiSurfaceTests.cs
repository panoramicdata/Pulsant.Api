using Refit;
using System.Reflection;
using static Pulsant.Api.Test.Support.Offenders;

namespace Pulsant.Api.Test.Core;

/// <summary>
/// Enforces the rules of docs/IMPLEMENTING.md on every endpoint interface, client property and model, so each category
/// added later is held to them.
/// </summary>
public partial class ApiSurfaceTests
{
	private const string InterfaceNamespace = "Pulsant.Api.Interfaces";
	private const string ModelNamespace = "Pulsant.Api.Models";

	private static readonly Type[] ExportedTypes = typeof(PulsantClient).Assembly.GetExportedTypes();

	private static readonly List<Type> Interfaces = [.. ExportedTypes.Where(t => t.IsInterface && t.Namespace == InterfaceNamespace)];

	private static readonly List<(Type Interface, MethodInfo Method, HttpMethodAttribute Attribute)> Operations =
		[.. Interfaces.SelectMany(t => t.GetMethods()
			.Select(m => (Interface: t, Method: m, Attribute: m.GetCustomAttribute<HttpMethodAttribute>()!)))];

	private static readonly List<Type> ModelTypes = [.. ExportedTypes.Where(t => t.Namespace is { } ns
		&& (ns == ModelNamespace || ns.StartsWith(ModelNamespace + ".", StringComparison.Ordinal))
		&& t.IsClass)];

	[Fact]
	public void PublicApi_HasNoOptionalParameters()
	{
		const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

		var optional = ExportedTypes
			.SelectMany(t => t.GetMethods(flags).Cast<MethodBase>().Concat(t.GetConstructors(flags))
				.Where(m => m.IsPublic || (!t.IsSealed && (m.IsFamily || m.IsFamilyOrAssembly)))
				.SelectMany(m => m.GetParameters()
					.Where(p => p.IsOptional || p.HasDefaultValue)
					.Select(p => $"{t.FullName}.{m.Name}({p.Name})")));

		AssertNone(optional, "the public API takes no optional parameters (Sonar S2360): pass CancellationToken.None or a null options object instead");
	}

	[Fact]
	public void EndpointInterfaces_ArePublic_WithOnlyPublicMembers()
	{
		Interfaces.Should().NotBeEmpty();
		AssertNone(
			typeof(PulsantClient).Assembly.GetTypes().Where(t => t.IsInterface && t.Namespace == InterfaceNamespace && !t.IsPublic).Select(t => t.Name),
			"every endpoint interface is exposed by a public PulsantClient property");
		AssertNone(
			Interfaces.SelectMany(t => t.GetMembers(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).Select(m => $"{t.Name}.{m.Name}")),
			"a non-public interface member cannot be implemented or mocked outside the library");
	}

	[Fact]
	public void EndpointMethods_AreRefitOperations_EndingWithACancellationToken()
		=> AssertNone(
			Operations.Where(o => o.Attribute is null
				|| o.Method.GetParameters() is not [.., { ParameterType: var last }] || last != typeof(CancellationToken))
				.Select(o => $"{o.Interface.Name}.{o.Method.Name}"),
			"every endpoint method has a Refit verb attribute and takes a required CancellationToken as its last parameter");

	[Fact]
	public void EndpointPaths_AreRelative_WithoutATrailingSlash()
		=> AssertNone(
			Operations.Where(o => o.Attribute is not null)
				.Select(o => (Name: $"{o.Interface.Name}.{o.Method.Name}", Path: o.Attribute.Path.Split('?')[0]))
				.Where(o => o.Path.Length == 0 || o.Path.StartsWith('/') || o.Path.EndsWith('/'))
				.Select(o => $"{o.Name}: {o.Path}"),
			"paths are relative to the api/ base URL (no leading slash) and, as Pulsant documents them, have no trailing slash");

	[Fact]
	public void EndpointMethods_ReturnModels_NotRawResponses()
		=> AssertNone(
			Operations.Where(o => !IsAllowedReturnType(o.Method.ReturnType)).Select(o => $"{o.Interface.Name}.{o.Method.Name}: {o.Method.ReturnType}"),
			"methods return Task or Task<T>, never HttpResponseMessage or ApiResponse<T>, which bypass the error mapping");

	private static bool IsAllowedReturnType(Type type)
		=> type == typeof(Task)
			|| (type.IsGenericType
				&& type.GetGenericTypeDefinition() == typeof(Task<>)
				&& type.GetGenericArguments()[0] is var result
				&& result != typeof(HttpResponseMessage)
				&& !typeof(IApiResponse).IsAssignableFrom(result));

	[Fact]
	public void EveryInterface_HasExactlyOneClientProperty_AndNamesAreUnique()
	{
		var properties = typeof(PulsantClient).GetProperties().Where(p => p.PropertyType.Namespace == InterfaceNamespace).ToList();

		AssertNone(
			Interfaces.Where(i => properties.Count(p => p.PropertyType == i) != 1).Select(i => i.Name),
			"each endpoint interface is exposed by exactly one PulsantClient property");
		properties.Select(p => p.Name).Should().OnlyHaveUniqueItems();
		Interfaces.Select(i => i.Name).Should().OnlyHaveUniqueItems();
	}
}

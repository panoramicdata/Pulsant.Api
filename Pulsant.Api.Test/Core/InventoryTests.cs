using System.Reflection;
using static Pulsant.Api.Test.Support.Offenders;

namespace Pulsant.Api.Test.Core;

/// <summary>
/// Keeps <c>docs/endpoints/*.md</c> (one row per documented Pulsant REST operation) and the Refit interfaces in step:
/// every filled row names real interface methods whose verb and path match the row, and a real test; every Refit
/// operation is listed; and every category not named in <c>docs/pending-categories.txt</c> is fully implemented.
/// </summary>
public partial class InventoryTests
{
	/// <summary>The rows in docs/endpoints, deprecated ones included.</summary>
	private const int DocumentedRows = 12;

	/// <summary>The non-deprecated rows, each of which must be implemented once its category leaves pending-categories.txt.</summary>
	private const int DocumentedOperations = 12;

	private static readonly string RepoRoot = FindRepoRoot();
	private static readonly List<Row> Rows = ParseRows();
	private static readonly HashSet<string> PendingCategories = ReadPendingCategories();
	private static readonly List<Operation> Operations = FindOperations();

	public sealed record Row(string File, int Line, string Category, string Method, string Path, string[] ClientMethods, string[] Tests)
	{
		public bool IsDeprecated => Path.EndsWith("(deprecated)", StringComparison.Ordinal);

		public bool IsComplete => ClientMethods.Length > 0 && Tests.Length > 0;

		public bool IsStarted => ClientMethods.Length > 0 || Tests.Length > 0;

		public string NormalizedPath => Normalize(Path.Replace("(deprecated)", string.Empty, StringComparison.Ordinal).Trim());

		public override string ToString() => $"{File}:{Line} {Method} {Path}";
	}

	public sealed record Operation(string Interface, string Name, string Method, string NormalizedPath)
	{
		public string ClientMethod => $"{Interface}.{Name}";

		public override string ToString() => $"{ClientMethod} ({Method} {NormalizedPath})";
	}

	[Fact]
	public void Docs_HaveEveryDocumentedOperation()
	{
		Rows.Should().HaveCount(DocumentedRows, "docs/endpoints inventories every operation in the Pulsant API reference, one row each");
		Rows.Count(r => !r.IsDeprecated).Should().Be(DocumentedOperations);
	}

	[Fact]
	public void PendingCategories_AreCategoriesInTheDocs()
	{
		var categories = Rows.Select(r => r.Category).ToHashSet(StringComparer.Ordinal);

		AssertNone(PendingCategories.Where(c => !categories.Contains(c)), "every line of docs/pending-categories.txt must name a docs/endpoints file");
	}

	[Fact]
	public void NonPendingCategories_HaveEveryRowImplemented()
		=> AssertNone(
			Rows.Where(r => !r.IsDeprecated && !PendingCategories.Contains(r.Category) && !r.IsComplete).Select(r => r.ToString()),
			"a category not in docs/pending-categories.txt must fill Client method and Test on every non-deprecated row");

	[Fact]
	public void StartedRows_HaveBothClientMethodAndTest()
		=> AssertNone(Rows.Where(r => r.IsStarted && !r.IsComplete).Select(r => r.ToString()), "a row must fill both Client method and Test, or neither");

	[Fact]
	public void DeprecatedRows_AreNotImplemented()
		=> AssertNone(Rows.Where(r => r.IsDeprecated && r.IsStarted).Select(r => r.ToString()), "deprecated operations are not implemented");

	[Fact]
	public void ClientMethods_ExistAndMatchTheirRow()
	{
		var byName = Operations.ToLookup(o => o.ClientMethod, StringComparer.Ordinal);
		var offending = Rows
			.SelectMany(r => r.ClientMethods.Select(m => (Row: r, Name: m)))
			.Where(x => !byName[x.Name].Any(o => o.Method == x.Row.Method && o.NormalizedPath == x.Row.NormalizedPath))
			.Select(x => $"{x.Row}: {x.Name} " + (byName[x.Name].Any() ? $"is {string.Join(", ", byName[x.Name])}" : "does not exist"));

		AssertNone(offending, "each Client method must be a Refit method in Pulsant.Api whose verb and path (placeholder names ignored) match the row");
	}

	[Fact]
	public void Tests_Exist()
	{
		var tests = typeof(InventoryTests).Assembly.GetTypes()
			.SelectMany(t => t.GetMethods().Where(m => m.GetCustomAttributes<FactAttribute>(true).Any()).Select(m => $"{t.Name}.{m.Name}"))
			.ToHashSet(StringComparer.Ordinal);

		AssertNone(Rows.SelectMany(r => r.Tests.Where(t => !tests.Contains(t)).Select(t => $"{r}: {t}")), "each Test must be TestClass.TestMethod of a [Fact] or [Theory] in Pulsant.Api.Test");
	}

	[Fact]
	public void EveryRefitOperation_IsListed()
	{
		var listed = Rows.SelectMany(r => r.ClientMethods).ToHashSet(StringComparer.Ordinal);

		Operations.Should().NotBeEmpty();
		AssertNone(Operations.Where(o => !listed.Contains(o.ClientMethod)).Select(o => o.ToString()), "every Refit operation must appear in a docs/endpoints row");
	}
}

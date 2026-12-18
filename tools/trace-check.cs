// Coverage script for D-020 (decided in D-021, built in T-01).
// Run from the repository root:   dotnet run tools/trace-check.cs [-- --strict]
//
// Reports:
//   1. acceptance criteria (F-xx.AC-nn) without a test case (TC-xx), per feature;
//   2. test cases without a result;
//   3. bugs (BUG-xx) without a TC-xx;
//   4. TC traits in tests/ without a TC file, and automated TC files without a trait in tests/;
//   5. TC files that name an unknown criterion or no task.
// Progress = criteria proved by a full (not "partial") TC whose latest run passed / all active criteria.
// --strict: exit code 1 if any of 2..5 is found. Criteria without a TC never fail the run (they are expected until each task is done).
using System.Text.RegularExpressions;

var strict = args.Contains("--strict");
var root = FindRoot();
var featuresDir = Path.Combine(root, "docs", "02-features");
var testingDir = Path.Combine(root, "docs", "06-testing");
var testsDir = Path.Combine(root, "tests");

// 1. Criteria
var criterionPattern = new Regex(@"\*\*AC-(\d{2})\*\*");
var criteria = new List<(string Id, string Feature, bool Dropped)>();
foreach (var file in Directory.GetFiles(featuresDir, "F-*.md").Order())
{
    var feature = Path.GetFileName(file)[..4];
    foreach (var line in File.ReadLines(file))
    {
        var m = criterionPattern.Match(line);
        if (m.Success && line.TrimStart().StartsWith("- ["))
        {
            criteria.Add(($"{feature}.AC-{m.Groups[1].Value}", feature, line.Contains("Dropped", StringComparison.OrdinalIgnoreCase)));
        }
    }
}
var active = criteria.Where(c => !c.Dropped).ToList();
var knownCriteria = criteria.Select(c => c.Id).ToHashSet();

// 2. Test cases
var tcRefPattern = new Regex(@"(F-\d{2}\.AC-\d{2})(\s*\(partial\))?");
var tcs = new List<TestCase>();
foreach (var file in Directory.GetFiles(testingDir, "TC-*.md").Order())
{
    var lines = File.ReadAllLines(file);
    var id = Regex.Match(Path.GetFileName(file), @"^TC-\d+").Value;
    var header = lines.FirstOrDefault(l => l.StartsWith("Criteria:", StringComparison.Ordinal)) ?? "";
    var refs = tcRefPattern.Matches(header).Select(m => (Criterion: m.Groups[1].Value, Partial: m.Groups[2].Success)).ToList();
    var task = Regex.Match(header, @"Task:\s*(T-\d{2})").Groups[1].Value;
    var automated = Regex.IsMatch(header, @"Kind:\s*Automated");

    var results = new List<string>();
    var inResults = false;
    foreach (var line in lines)
    {
        if (line.StartsWith("## ", StringComparison.Ordinal))
        {
            inResults = line.StartsWith("## Results", StringComparison.Ordinal);
            continue;
        }

        // A result row starts with a date: | 2026-12-18 | build | Pass | — |
        if (inResults && Regex.IsMatch(line, @"^\|\s*\d{4}-\d{2}-\d{2}"))
        {
            var cells = line.Split('|', StringSplitOptions.TrimEntries);
            results.Add(cells.Length > 3 ? cells[3] : "");
        }
    }

    tcs.Add(new TestCase(id, Path.GetFileName(file), refs, task, automated, results.LastOrDefault()));
}

// 3. Bugs
var bugsWithoutTc = Directory.GetFiles(testingDir, "BUG-*.md").Order()
    .Where(f => !Regex.IsMatch(File.ReadAllText(f), @"\bTC-\d+"))
    .Select(Path.GetFileName)
    .ToList();

// 4. Traits in the test code
var traitPattern = new Regex(@"Trait\(\s*""TC""\s*,\s*""(TC-\d+)""\s*\)");
var traits = Directory.Exists(testsDir)
    ? Directory.GetFiles(testsDir, "*.cs", SearchOption.AllDirectories)
        .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
        .SelectMany(f => traitPattern.Matches(File.ReadAllText(f)).Select(m => m.Groups[1].Value))
        .ToHashSet()
    : [];
var tcIds = tcs.Select(t => t.Id).ToHashSet();

// Report
var problems = 0;
Console.WriteLine("# Traceability check (D-020)");
Console.WriteLine();
Console.WriteLine($"Criteria: {active.Count} active ({criteria.Count - active.Count} dropped) · Test cases: {tcs.Count} · Bugs: {Directory.GetFiles(testingDir, "BUG-*.md").Length}");
Console.WriteLine();

Console.WriteLine("## Criteria per feature");
Console.WriteLine("| Feature | Criteria | With full TC | Partial only | No TC | Passing (full TC, latest run Pass) |");
Console.WriteLine("|---|---|---|---|---|---|");
var passingTotal = 0;
foreach (var group in active.GroupBy(c => c.Feature))
{
    int full = 0, partial = 0, none = 0, passing = 0;
    foreach (var c in group)
    {
        var refs = tcs.SelectMany(t => t.Refs.Where(r => r.Criterion == c.Id).Select(r => (Tc: t, r.Partial))).ToList();
        if (refs.Any(r => !r.Partial))
        {
            full++;
            if (refs.Any(r => !r.Partial && IsPass(r.Tc.LatestResult)))
            {
                passing++;
            }
        }
        else if (refs.Count > 0)
        {
            partial++;
        }
        else
        {
            none++;
        }
    }

    passingTotal += passing;
    Console.WriteLine($"| {group.Key} | {group.Count()} | {full} | {partial} | {none} | {passing} |");
}

Console.WriteLine();
var percent = active.Count == 0 ? 0 : 100.0 * passingTotal / active.Count;
Console.WriteLine($"**Progress:** {passingTotal} of {active.Count} criteria proved by a passing test ({percent:0.0} %).");
Console.WriteLine();

Section("Test cases without a result", tcs.Where(t => t.LatestResult is null).Select(t => t.File));
Section("Bugs without a TC-xx", bugsWithoutTc!);
Section("TC traits in tests/ without a TC file", traits.Where(t => !tcIds.Contains(t)).Order());
Section("Automated TC files without a trait in tests/", tcs.Where(t => t.Automated && !traits.Contains(t.Id)).Select(t => t.File));
Section("TC files naming an unknown criterion", tcs.SelectMany(t => t.Refs.Where(r => !knownCriteria.Contains(r.Criterion)).Select(r => $"{t.File}: {r.Criterion}")));
Section("TC files without a criterion or a task", tcs.Where(t => t.Refs.Count == 0 || t.Task.Length == 0).Select(t => t.File));

Console.WriteLine("## Test cases");
Console.WriteLine("| TC | Task | Criteria | Latest result |");
Console.WriteLine("|---|---|---|---|");
foreach (var t in tcs)
{
    var refs = string.Join(", ", t.Refs.Select(r => r.Partial ? r.Criterion + " (partial)" : r.Criterion));
    Console.WriteLine($"| {t.Id} | {t.Task} | {refs} | {t.LatestResult ?? "—"} |");
}

return strict && problems > 0 ? 1 : 0;

void Section(string title, IEnumerable<string> items)
{
    var list = items.ToList();
    Console.WriteLine($"## {title}: {list.Count}");
    foreach (var item in list)
    {
        Console.WriteLine($"- {item}");
    }

    Console.WriteLine();
    problems += list.Count;
}

static bool IsPass(string? result) => result is not null && result.StartsWith("Pass", StringComparison.OrdinalIgnoreCase);

static string FindRoot()
{
    for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "GeoAssets.slnx")))
        {
            return dir.FullName;
        }
    }

    throw new InvalidOperationException("Run from inside the GeoAssets repository (GeoAssets.slnx not found).");
}

record TestCase(string Id, string File, List<(string Criterion, bool Partial)> Refs, string Task, bool Automated, string? LatestResult);

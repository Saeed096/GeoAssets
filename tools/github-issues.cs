// Writes the GitHub issues from the feature and task files (D-027). The files are the reference; the issues are a view.
// Run from the repository root:   dotnet run tools/github-issues.cs [-- --apply]
// Without --apply it only lists the changes. Running it again changes only what is different.
// Needs the GitHub CLI (gh), signed in with write access. Push the files first: the issues link to them on master.
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

var apply = args.Contains("--apply");
Console.OutputEncoding = Encoding.UTF8;
var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "GeoAssets.slnx")))
{
    Console.Error.WriteLine("Run it from the repository root.");
    return 1;
}

var repo = Run("gh", ["repo", "view", "--json", "nameWithOwner", "--jq", ".nameWithOwner"]).Trim();
var files = $"https://github.com/{repo}/blob/master/";

// The epics are the phases of the estimate table in docs/04-planning/README.md.
(string Title, int From, int To)[] epics =
[
    ("Epic 1 — Foundation and risks", 1, 7),
    ("Epic 2 — Features", 8, 16),
    ("Epic 3 — Verification", 17, 20),
    ("Epic 4 — Delivery", 21, 21),
];

var features = ReadItems("docs/02-features", "F");
var tasks = ReadItems("docs/04-planning", "T");
var orphan = tasks.Find(t => epics.Count(e => t.Number >= e.From && t.Number <= e.To) != 1);
if (orphan is not null)
{
    Console.Error.WriteLine($"{orphan.Id} belongs to no epic: update the epics in this script.");
    return 1;
}

var progress = Regex.Match(Run("dotnet", ["run", "tools/trace-check.cs"]), @"\*\*Progress:\*\* (.+)").Groups[1].Value.Trim();

var plan = new List<Planned> { new("tracker", "tracker", "Tracker — GeoAssets POC", null, false) };
plan.AddRange(epics.Select((e, i) => new Planned($"E{i}", "epic", e.Title, "tracker", TasksOf(e).All(t => t.Done))));
plan.AddRange(features.Select(f => new Planned(f.Id, "feature", $"{f.Id} — {f.Title}", "tracker", f.Done)));
plan.AddRange(tasks.Select(t => new Planned(
    t.Id, "task", $"{t.Id} — {t.Title}", $"E{Array.FindIndex(epics, e => t.Number >= e.From && t.Number <= e.To)}", t.Done)));

var issues = LoadIssues();

string[][] labels =
[
    ["tracker", "5319E7", "The one issue that shows the whole plan"],
    ["epic", "3E4B9E", "A phase of the plan"],
    ["feature", "0E8A16", "A feature F-xx"],
    ["task", "FBCA04", "A task T-xx"],
];
var existingLabels = Run("gh", ["label", "list", "--limit", "200", "--json", "name", "--jq", ".[].name"])
    .Split('\n', StringSplitOptions.TrimEntries);
foreach (var label in labels.Where(l => !existingLabels.Contains(l[0])))
{
    Change($"label   {label[0]}", () => Run("gh", ["label", "create", label[0], "--color", label[1], "--description", label[2]]));
}

// 1. Create what is missing, so every issue has a number to link to.
foreach (var item in plan.Where(p => !issues.ContainsKey(p.Key)))
{
    Change($"create  {item.Title}", () =>
    {
        Run("gh", ["issue", "create", "--title", item.Title, "--label", item.Label, "--body", "Being written from the repository files."]);
        Thread.Sleep(1000); // stay under GitHub's limit for creating content
    });
}

if (apply)
{
    issues = LoadIssues();
}

// 2. Titles, texts and open/closed state. The tracker is closed by hand.
foreach (var item in plan.Where(p => issues.ContainsKey(p.Key)))
{
    var issue = issues[item.Key];
    var number = issue.Number.ToString();
    var body = BodyOf(item);
    if (issue.Title != item.Title || issue.Body.ReplaceLineEndings("\n").Trim() != body.Trim())
    {
        Change($"update  #{number} {item.Title}", () => Run("gh", ["issue", "edit", number, "--title", item.Title, "--body-file", "-"], body));
    }

    if (item.Done && issue.Open)
    {
        Change($"close   #{number} {item.Title}", () => Run("gh", ["issue", "close", number, "--reason", "completed"]));
    }
    else if (!item.Done && !issue.Open && item.Key != "tracker")
    {
        Change($"reopen  #{number} {item.Title}", () => Run("gh", ["issue", "reopen", number]));
    }
}

// 3. Parents.
foreach (var group in plan.Where(p => p.Parent is not null).GroupBy(p => p.Parent!).Where(g => issues.ContainsKey(g.Key)))
{
    var parent = issues[group.Key].Number;
    var children = Run("gh", ["api", "--paginate", $"repos/{repo}/issues/{parent}/sub_issues?per_page=100", "--jq", ".[].number"])
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToHashSet();
    foreach (var item in group.Where(i => issues.TryGetValue(i.Key, out var issue) && !children.Contains(issue.Number)))
    {
        Change($"parent  {item.Title} -> #{parent}", () => Run("gh",
            ["api", "-X", "POST", $"repos/{repo}/issues/{parent}/sub_issues", "-F", $"sub_issue_id={issues[item.Key].Id}", "-F", "replace_parent=true"]));
    }
}

if (issues.TryGetValue("tracker", out var tracker)
    && Run("gh", ["issue", "view", tracker.Number.ToString(), "--json", "isPinned", "--jq", ".isPinned"]).Trim() != "true")
{
    Change($"pin     #{tracker.Number}", () => Run("gh", ["issue", "pin", tracker.Number.ToString()]));
}

Console.WriteLine(apply ? "Done." : "Preview only. Add -- --apply to write to GitHub.");
return 0;

IEnumerable<Item> TasksOf((string Title, int From, int To) epic) => tasks.Where(t => t.Number >= epic.From && t.Number <= epic.To);

void Change(string text, Action action)
{
    Console.WriteLine(text);
    if (apply)
    {
        action();
    }
}

List<Item> ReadItems(string folder, string prefix) =>
    Directory.GetFiles(Path.Combine(root, folder), $"{prefix}-*.md").Order(StringComparer.Ordinal).Select(file =>
    {
        var text = File.ReadAllText(file);
        var title = Regex.Match(text, $@"^# ({prefix}-\d+) — (.+?)\r?$", RegexOptions.Multiline);
        var served = Regex.Match(text, @"^Features: (.+?)\r?$", RegexOptions.Multiline).Groups[1].Value;
        return new Item(
            title.Groups[1].Value,
            int.Parse(title.Groups[1].Value[(prefix.Length + 1)..]),
            title.Groups[2].Value,
            Regex.IsMatch(text, @"^Status: Done\b", RegexOptions.Multiline),
            Regex.Match(text, @"^Size: ([SML])", RegexOptions.Multiline).Groups[1].Value,
            [.. Regex.Matches(served, @"F-\d+").Select(m => m.Value)],
            folder + "/" + Path.GetFileName(file));
    }).ToList();

string BodyOf(Planned item)
{
    var body = new StringBuilder();
    if (item.Label == "task")
    {
        var task = tasks.Single(t => t.Id == item.Key);
        body.AppendLine($"**Status:** {(task.Done ? "Done" : "Not done yet")} · **Size:** {task.Size}");
        body.AppendLine().AppendLine($"**Details:** [{task.Id} in the repository]({files}{task.File})");
        body.AppendLine().AppendLine("**Features it serves:**").AppendLine();
        task.Features.ForEach(f => body.AppendLine($"- {Link(f)}"));
    }
    else if (item.Label == "feature")
    {
        var feature = features.Single(f => f.Id == item.Key);
        body.AppendLine($"**Details and acceptance criteria:** [{feature.Id} in the repository]({files}{feature.File})");
        body.AppendLine().AppendLine("**Tasks that build it:**").AppendLine();
        AddTasks(body, tasks.Where(t => t.Features.Contains(feature.Id)));
        body.AppendLine().AppendLine("This issue closes when every acceptance criterion has a passing test, not only when its tasks are done.");
    }
    else if (item.Label == "epic")
    {
        var own = TasksOf(epics[int.Parse(item.Key[1..])]).ToList();
        body.AppendLine($"**Tasks done:** {own.Count(t => t.Done)} of {own.Count}").AppendLine();
        AddTasks(body, own);
    }
    else
    {
        body.AppendLine("The plan of the GeoAssets POC: a bilingual (Arabic first) web system to register field assets on a map.").AppendLine();
        body.AppendLine($"**Tasks done:** {tasks.Count(t => t.Done)} of {tasks.Count}").AppendLine();
        body.AppendLine($"**Tested progress:** {progress}").AppendLine();
        body.AppendLine("## Epics and tasks");
        for (var i = 0; i < epics.Length; i++)
        {
            var own = TasksOf(epics[i]).ToList();
            body.AppendLine().AppendLine($"### {Link($"E{i}")} ({own.Count(t => t.Done)} of {own.Count})").AppendLine();
            AddTasks(body, own);
        }

        body.AppendLine().AppendLine("## Features").AppendLine();
        features.ForEach(f => body.AppendLine($"- [{(f.Done ? 'x' : ' ')}] {Link(f.Id)}"));
        body.AppendLine().AppendLine($"Order and estimate: [plan]({files}docs/04-planning/README.md).");
    }

    body.AppendLine().AppendLine("---");
    body.Append("*Written from the repository files by `tools/github-issues.cs`. Edit the files, not this text; comments are kept.*");
    return body.ToString().ReplaceLineEndings("\n");
}

void AddTasks(StringBuilder body, IEnumerable<Item> list)
{
    foreach (var task in list)
    {
        body.AppendLine($"- [{(task.Done ? 'x' : ' ')}] {Link(task.Id)}");
    }
}

// "#12 T-05 — title": GitHub turns the number into a link.
string Link(string key) => (issues.TryGetValue(key, out var issue) ? $"#{issue.Number} " : "") + plan.Single(p => p.Key == key).Title;

Dictionary<string, Issue> LoadIssues()
{
    var found = new Dictionary<string, Issue>();
    using var json = JsonDocument.Parse(Run("gh", ["api", "--paginate", "--slurp", $"repos/{repo}/issues?state=all&per_page=100"]));
    foreach (var issue in json.RootElement.EnumerateArray().SelectMany(page => page.EnumerateArray())
                 .Where(i => !i.TryGetProperty("pull_request", out _)))
    {
        var title = issue.GetProperty("title").GetString()!;
        var names = issue.GetProperty("labels").EnumerateArray().Select(l => l.GetProperty("name").GetString()).ToList();
        // Only labelled issues are ours: on a public repository anyone can open an issue, but not label it.
        // Matched by the part before the dash (T-05, Epic 1, Tracker), so a new title updates the same issue.
        var key = plan.Find(p => names.Contains(p.Label) && title.Split(" — ")[0] == p.Title.Split(" — ")[0])?.Key;
        if (key is null)
        {
            continue;
        }

        if (!found.TryAdd(key, new Issue(
                issue.GetProperty("id").GetInt64(), issue.GetProperty("number").GetInt32(), title,
                issue.GetProperty("body").GetString() ?? "", issue.GetProperty("state").GetString() == "open")))
        {
            throw new InvalidOperationException($"Two issues for '{title}'.");
        }
    }

    return found;
}

static string Run(string program, string[] arguments, string? input = null)
{
    var info = new ProcessStartInfo(program, arguments)
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        RedirectStandardInput = true,
        StandardOutputEncoding = Encoding.UTF8,
        StandardErrorEncoding = Encoding.UTF8,
        StandardInputEncoding = new UTF8Encoding(false),
    };
    using var process = Process.Start(info)!;
    process.StandardInput.Write(input);
    process.StandardInput.Close();
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return process.ExitCode == 0
        ? output
        : throw new InvalidOperationException($"{program} {string.Join(' ', arguments.Take(3))}: {error.Result}");
}

record Item(string Id, int Number, string Title, bool Done, string Size, List<string> Features, string File);

record Planned(string Key, string Label, string Title, string? Parent, bool Done);

record Issue(long Id, int Number, string Title, string Body, bool Open);

// Release helper used by the release workflows. Run from the repository root:
//   dotnet run scripts/Release.cs -- version              Print the version (Version in Directory.Build.props)
//   dotnet run scripts/Release.cs -- prepare <version>    Update the files for a release of <version>
//   dotnet run scripts/Release.cs -- check [--pr]         Check that the repository is ready to release its version
//   dotnet run scripts/Release.cs -- notes                Print the CHANGELOG.md section of the version (the release notes)
// Exit code 1 when the version is invalid or any check fails.
//
// prepare (needs gh and GH_TOKEN)
//   - Sets Version in Directory.Build.props
//   - Adds the section of the version to CHANGELOG.md, drafted from the pull requests merged since the latest tag
//     (GitHub's generated release notes, categorized by the labels in .github/release.yml)
// check
//   - The version has 4 numbers and is greater than every v* tag on origin
//   - CHANGELOG.md has the section "## [<version>] - yyyy-MM-dd" with at least one item
//   - --pr: the v<version> tag does not exist. Not checked when releasing, so that a failed release can be re-run.
#:property PublishAot=false

using System.Diagnostics;
using System.Text.RegularExpressions;

const string PropsPath = "Directory.Build.props";
const string ChangelogPath = "CHANGELOG.md";
var versionElement = new Regex("<Version>([^<]*)</Version>");

switch (args)
{
    case ["version"]:
        Console.WriteLine(ReadVersion());
        return 0;
    case ["prepare", var v]:
        return Prepare(v);
    case ["check"]:
        return Check(pr: false);
    case ["check", "--pr"]:
        return Check(pr: true);
    case ["notes"]:
        return FindSection(ReadVersion()) is { } notes ? Print(notes) : Fail($"No section of {ReadVersion()} in {ChangelogPath}");
    default:
        Console.Error.WriteLine("Usage: version | prepare <version> | check [--pr] | notes");
        return 1;
}

int Prepare(string versionText)
{
    if (ParseVersion(versionText) is not { } version) return Fail($"Not a version of 4 numbers: {versionText}");
    var tags = RemoteTags();
    if (ValidateAgainstTags(version, tags, allowExistingTag: false) is { } error) return Fail(error);

    Edit(PropsPath, (text, _) => versionElement.Replace(text, $"<Version>{version}</Version>", 1));

    string[] ghArgs = ["api", "repos/{owner}/{repo}/releases/generate-notes", "-f", $"tag_name=v{version}", "-f", "target_commitish=main", "--jq", ".body"];
    if (tags.Count > 0) ghArgs = [.. ghArgs, "-f", $"previous_tag_name=v{tags.Max()}"];
    var items = ToChangelog(Run("gh", ghArgs));
    Edit(ChangelogPath, (text, nl) =>
    {
        var section = $"## [{version}] - {DateTime.Now:yyyy-MM-dd}{nl}{nl}"
            + (items.Count > 0 ? string.Join(nl, items) : "<!-- No pull request to list (all are labeled internal, or none was merged). Write the changes here, or the check fails. -->")
            + nl + nl;
        var first = text.IndexOf("\n## [", StringComparison.Ordinal);
        return first < 0 ? text.TrimEnd() + nl + nl + section : text[..(first + 1)] + section + text[(first + 1)..];
    });
    return 0;
}

int Check(bool pr)
{
    var versionText = ReadVersion();
    if (ParseVersion(versionText) is not { } version) return Fail($"Not a version of 4 numbers in {PropsPath}: {versionText}");
    var errors = new List<string>();
    if (ValidateAgainstTags(version, RemoteTags(), allowExistingTag: !pr) is { } tagError) errors.Add(tagError);
    if (!Regex.IsMatch(File.ReadAllText(ChangelogPath), $@"^## \[{Regex.Escape(versionText)}\] - \d{{4}}-\d{{2}}-\d{{2}}\r?$", RegexOptions.Multiline))
        errors.Add($"{ChangelogPath} has no heading \"## [{versionText}] - yyyy-MM-dd\"");
    else if (FindSection(versionText) is not { } section || !Regex.IsMatch(section, @"^\* \S", RegexOptions.Multiline))
        errors.Add($"The section of {versionText} in {ChangelogPath} has no item");

    errors.ForEach(e => Console.Error.WriteLine($"error: {e}"));
    return errors.Count == 0 ? 0 : 1;
}

// GitHub's generated notes: "## What's Changed", "### <category>", "* <title> by @<user> in <url>", "## New Contributors", "**Full Changelog**: ..."
// Keeps the categories and the items, with a link to the pull request instead of the author.
static List<string> ToChangelog(string notes)
{
    var item = new Regex(@"^\* (?<title>.+) by @\S+ in (?<url>https://\S+/pull/(?<number>\d+))$");
    var lines = new List<string>();
    foreach (var raw in notes.Split('\n').Select(l => l.TrimEnd('\r')))
    {
        if (raw.StartsWith("## New Contributors", StringComparison.Ordinal)) break;
        if (raw.StartsWith("### ", StringComparison.Ordinal))
        {
            if (lines.Count > 0) lines.Add("");
            lines.AddRange([raw, ""]);
        }
        else if (item.Match(raw) is { Success: true } m)
            lines.Add($"* {m.Groups["title"].Value} ([#{m.Groups["number"].Value}]({m.Groups["url"].Value}))");
    }
    return lines.Any(l => l.StartsWith("* ", StringComparison.Ordinal)) ? lines : [];
}

string ReadVersion() => versionElement.Match(File.ReadAllText(PropsPath)).Groups[1].Value;

// The body of "## [<version>] ..." up to the next "## " heading, or null when there is no such section
static string? FindSection(string version)
{
    var m = Regex.Match(File.ReadAllText(ChangelogPath), $@"^## \[{Regex.Escape(version)}\][^\n]*\n(?<body>.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
    return m.Success ? m.Groups["body"].Value.Trim() : null;
}

// Rejects leading zeros, so that the text of a tag is the same as the version it is compared with
static Version? ParseVersion(string text) =>
    Regex.IsMatch(text, @"^(0|[1-9]\d*)(\.(0|[1-9]\d*)){3}$") && Version.TryParse(text, out var v) ? v : null;

static List<Version> RemoteTags() =>
    Run("git", "ls-remote", "--tags", "--refs", "origin", "refs/tags/v*")
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(l => ParseVersion(l[(l.LastIndexOf("refs/tags/v", StringComparison.Ordinal) + "refs/tags/v".Length)..].Trim()))
        .OfType<Version>()
        .ToList();

// ponytail: the version must be greater than every tag, so an older line cannot be released. Compare within the line once maintenance branches exist.
static string? ValidateAgainstTags(Version version, List<Version> tags, bool allowExistingTag)
{
    if (tags.Contains(version)) return allowExistingTag ? null : $"Tag v{version} already exists";
    var latest = tags.DefaultIfEmpty().Max();
    return latest is not null && version <= latest ? $"{version} is not greater than the latest tag v{latest}" : null;
}

static void Edit(string path, Func<string, string, string> edit)
{
    var text = File.ReadAllText(path);
    var updated = edit(text, text.Contains("\r\n") ? "\r\n" : "\n");
    if (updated != text) File.WriteAllText(path, updated);
}

static string Run(string fileName, params string[] arguments)
{
    var psi = new ProcessStartInfo(fileName, arguments) { RedirectStandardOutput = true };
    using var process = Process.Start(psi)!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException($"{fileName} {string.Join(' ', arguments)} exited with {process.ExitCode}");
    return output;
}

static int Print(string text)
{
    Console.WriteLine(text);
    return 0;
}

static int Fail(string message)
{
    Console.Error.WriteLine($"error: {message}");
    return 1;
}

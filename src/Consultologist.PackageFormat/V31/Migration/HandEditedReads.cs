using Consultologist.PackageFormat.V31.Templates;

namespace Consultologist.PackageFormat.V31.Migration;

/// <summary>
/// #1549 (ruling 4, D14): after the operator's hand edits are laid over a migration, the reads it moved to their own
/// paragraph (<see cref="Migration31Result.MovedReads"/>, <see cref="Migration31Result.SeparatedReads"/>) are counted again for
/// the files the edits touched: a file the edit deleted holds none, and an edited file holds those its body still separates
/// by a blank line. The route's owner notice (A11-020) and the fixtures' comparison read the same count.
/// </summary>
public static class HandEditedReads
{
    /// <summary>
    /// <paramref name="overlaid"/> (<paramref name="migrated"/> with its files edited or deleted at <paramref name="touched"/>)
    /// with <see cref="Migration31Result.MovedReads"/> and <see cref="Migration31Result.SeparatedReads"/> counted again
    /// for those paths. A file with a header that the edit rewrote counts a read when <see cref="MarkdownLineEndings.Separations"/>
    /// finds it separated from a line of text that is either one the migration separated in that file or one the operator
    /// separated as the pass would have: a block read (its role in the edited package, <see cref="TagRole.BlockRead"/>)
    /// that stood with literal text beside it on its line in the migrated file. A paragraph the body had already, an inline
    /// read, or any other tag-ended line, is no separated read. A package the checker cannot read counts none for an
    /// edited file.
    /// </summary>
    public static Migration31Result Recount(Migration31Result migrated, Migration31Result overlaid, IEnumerable<string> touched, TypeRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(migrated);
        ArgumentNullException.ThrowIfNull(overlaid);
        ArgumentNullException.ThrowIfNull(registry);
        var moved = new Dictionary<string, int>(migrated.MovedReads, StringComparer.Ordinal);
        var separated = new Dictionary<string, IReadOnlyList<string>>(migrated.SeparatedReads, StringComparer.Ordinal);
        var edited = new List<string>();
        foreach (var path in touched.Distinct(StringComparer.Ordinal))
        {
            moved.Remove(path);
            separated.Remove(path);
            if (path.EndsWith(".md", StringComparison.Ordinal) && overlaid.Files.ContainsKey(path))
                edited.Add(path);
        }

        if (edited.Count > 0 && RolesOf(overlaid, registry) is { } roles)
        {
            foreach (var path in edited.Order(StringComparer.Ordinal))
            {
                if (SeparatedReadsIn(overlaid.Files[path], migrated, path, roles) is { Count: > 0 } reads)
                {
                    moved[path] = reads.Count;
                    separated[path] = reads;
                }
            }
        }

        return overlaid with { MovedReads = moved, SeparatedReads = separated };
    }

    /// <summary>
    /// #1549 (D14): the file <paramref name="notice"/> names when it is A10-093 (either wording), as
    /// a stored migration report holds it; otherwise null. For a rerun's answer, which has no migration result.
    /// </summary>
    public static string? FileOfNotice(string notice)
    {
        const string Tail = ": at specVersion 31 a markdown_block read stands alone on its line.";
        if (!notice.StartsWith("In '", StringComparison.Ordinal) || !notice.EndsWith(Tail, StringComparison.Ordinal))
            return null;
        foreach (var middle in new[] { "', the read ", "', the reads " })
        {
            var at = notice.IndexOf(middle, StringComparison.Ordinal);
            if (at > 4 && (notice.Contains(" now starts its own line, after a blank line", StringComparison.Ordinal)
                || notice.Contains(" now start their own lines, after a blank line", StringComparison.Ordinal)))
                return notice[4..at];
        }

        return null;
    }

    /// <summary>The roles of every site's tags in <paramref name="result"/> as publish reads them; none when the reader, the type rules or the resolver refuse the package.</summary>
    private static SiteRoles? RolesOf(Migration31Result result, TypeRegistry registry)
    {
        var upload = result.Files.ToDictionary(f => f.Key, f => System.Text.Encoding.UTF8.GetBytes(f.Value), StringComparer.Ordinal);
        upload["manifest.json"] = System.Text.Encoding.UTF8.GetBytes(result.ManifestJson);
        if (SourceParser.Parse(upload, registry.Names).Package is not { } package
            || SourceTypes.Check(package, registry).Types is not { } types
            || SourceResolve.Check(package, types).Item2 is not { } resolution)
            return null;
        return SourceTemplates.Readable(package, types, resolution, registry).Roles;
    }

    private static List<string> SeparatedReadsIn(string text, Migration31Result migrated, string path, SiteRoles roles)
    {
        if (FrontMatter.Split(text) is not { } split)
            return [];
        var body = split.Body;
        var theirs = migrated.SeparatedReads.GetValueOrDefault(path) ?? [];
        var before = migrated.Files.TryGetValue(path, out var file) ? FrontMatter.Split(file)?.Body : null;
        var (tags, _) = TemplateTags.Scan(body);
        var role = roles.Of(path, body);
        var candidates = tags.Where(t => theirs.Contains(body[t.Start..t.End]) || (before is not null && role(t) == TagRole.BlockRead && HasTextBeside(before, body[t.Start..t.End])))
            .Select(t => body[t.Start..t.End])
            .ToHashSet(StringComparer.Ordinal);
        var at = MarkdownLineEndings.Separations(body, candidates).Select(s => s.Tag).ToHashSet();
        return tags.Where(t => at.Contains(t.Start)).Select(t => body[t.Start..t.End]).ToList();
    }

    /// <summary>Whether a tag written <paramref name="tag"/> stands in <paramref name="body"/> on a line with literal text (more than white space) beside it.</summary>
    private static bool HasTextBeside(string body, string tag)
    {
        var (tags, _) = TemplateTags.Scan(body);
        foreach (var found in tags.Where(t => body[t.Start..t.End] == tag))
        {
            var start = body.LastIndexOf('\n', Math.Max(found.Start - 1, 0)) + 1;
            var end = body.IndexOf('\n', found.End) is var next and >= 0 ? next : body.Length;
            var line = body[start..end];
            foreach (var other in tags.Where(t => t.Start >= start && t.End <= end).OrderByDescending(t => t.Start))
                line = line.Remove(other.Start - start, other.End - other.Start);
            if (line.Trim().Length > 0)
                return true;
        }

        return false;
    }
}

using System.Globalization;
using System.Text.Json.Nodes;

namespace Consultologist.PackageFormat.V31.Templates;

/// <summary>
/// #1505 (specVersion 31, area 08; part 06 § 6.4): what one output of a body writes: the tag's output, the chain's final
/// value as written (<paramref name="Expression"/>: the path or literal, a built-in step appended, the last renderer's
/// <c>renderer.&lt;id&gt;</c> after a renderer step), its <paramref name="Format"/> (<c>null</c> when it cannot be said) and
/// whether a renderer made it (<paramref name="Rendered"/>: its text is the renderer's format, never escaped, D7).
/// </summary>
public sealed record WrittenOutput(TemplateOutput Output, string Expression, JsonNode? Format, bool Rendered);

/// <summary>
/// #1505 (specVersion 31, area 08; part 06 § 6.4; D7, D8, D9): a deliverable's strict formats, held once the dialect has
/// typed its body and expanded the snippets it places. A <c>markdown_block</c> deliverable writes no object or list
/// (S06-021, <c>Use a renderer or a node</c>), and each output of plain text, a string, a number or a boolean it writes,
/// in its body or in a Markdown snippet it places, is escaped, as is a plain-text snippet it places, once, whole (D7's
/// <c>escapes</c>). A <c>plaintext</c> deliverable writes no Markdown, read (S06-021, <c>Convert it in a node</c>; a
/// Markdown snippet it places too) or in its own text (S06-022, D9), and no object or list (S06-021). An object
/// deliverable's body is one tag writing <c>node.&lt;x&gt;.value</c> of its format and nothing else (S06-023, D8). A
/// deliverable whose <c>format</c> is none of these is S06-020's (<see cref="SourceDeliverables"/>) and is not judged
/// here. Never throws on package content.
/// </summary>
public static partial class SourceTemplates
{
    /// <summary>The first non-space characters of a line that make it Markdown in a <c>plaintext</c> deliverable (D9).</summary>
    private const string MarkdownStarts = "#-*>";

    /// <summary>How much of a line S06-022 quotes (D9).</summary>
    private const int QuotedLine = 40;

    /// <summary>
    /// D8: the one read an object deliverable's body writes, when <paramref name="syntax"/> is of that form: unfaulted, and
    /// exactly one tag, an unpiped output of one path <c>node.&lt;x&gt;.value</c> (or deeper, ending in <c>.value</c>), with
    /// nothing before it and at most a final line end after it (its whitespace marks are the tag's); otherwise <c>null</c>.
    /// The one definition of the form: publish refuses a body not of it (S06-023), and the run reads the value it names.
    /// </summary>
    internal static string? OneValueRead(TemplateSyntax syntax)
    {
        ArgumentNullException.ThrowIfNull(syntax);
        if (syntax.Faults.Count != 0 || syntax.Tags.Count != 1 || syntax.Outputs.Count != 1)
            return null;
        var output = syntax.Outputs[0];
        if (output is not { Pipes.Count: 0, Paths.Count: 1, Path: { } path } || path.Split('.') is not ["node", _, .., "value"])
            return null;
        var after = syntax.Text[Math.Clamp(output.Tag.End, 0, syntax.Text.Length)..];
        return output.Tag.Start == 0 && after is ("" or "\n" or "\r\n") ? path : null;
    }

    private sealed partial class Context
    {
        /// <summary>
        /// <paramref name="body"/>, the body of <paramref name="deliverable"/> with its units, held to its format: its
        /// refusals added, and, for a <c>markdown_block</c> deliverable, its <see cref="CheckedBody.Escapes"/> set.
        /// <paramref name="refused"/> is whether checking the body (its reads, its units) already said a refusal.
        /// </summary>
        private CheckedBody Deliverable(CheckedBody body, SourceDeliverable deliverable, bool refused)
        {
            var formats = resolution.Tree.FormatsOf(body.Host.Frame);
            var format = deliverable.Header["format"];
            if (FormatTypes.Shape(format, formats) != FormatShape.Object)
                MayBeReleasedEmpty(body, deliverable);
            FixedTextForEveryItem(body, deliverable);
            switch (SourceLayout.Text(format))
            {
                case "markdown_block":
                    Reads(body, deliverable, "markdown_block", formats);
                    var escapes = new List<(string? Unit, string At)>();
                    Escapes(body, null, formats, escapes, 0);
                    return body with { Escapes = escapes };
                case "plaintext":
                    Reads(body, deliverable, "plaintext", formats);
                    MarkdownLines(body.Syntax, deliverable);
                    return body;
                case var _ when FormatTypes.Shape(format, formats) == FormatShape.Object:
                    if (!OneValue(body, format, formats, refused))
                        Refusals.Add(DeliverableSentences.IsObject(deliverable.Id, TypeStrings.Print(format, formats), deliverable.Path));
                    return body;
                default:
                    return body;
            }
        }

        /// <summary>
        /// #1508 (ruled by the owner, Q3 of 2026-11-26; R15) A11-010, a warning: a text deliverable with no <c>if</c> and
        /// <c>whenEmpty: release</c> that reads at least one node, in its body or a unit it places, where every node and check it
        /// reads may not run (<see cref="ScopeTree.AlwaysValued"/> false: it can be skipped, and read as null), could be
        /// composed empty and released. Its other reads (an input, the profile, a run fact) are not judged.
        /// </summary>
        private void MayBeReleasedEmpty(CheckedBody body, SourceDeliverable deliverable)
        {
            if (deliverable.Header["if"] is not null || SourceLayout.Text(deliverable.Header["whenEmpty"]) != "release")
                return;
            var sources = PackageTemplates.Placed(body).SelectMany(b => b.Body.Reads)
                .Select(r => (r.RootedHead ?? r.Head)?.Split('.') is [var root and ("node" or "check"), var id, ..] ? (Root: root, Node: body.Host.Frame.Visible(root, id)) : default)
                .Where(s => s.Node is not null)
                .ToList();
            if (sources.Any(s => s.Root == "node") && sources.All(s => !ScopeTree.AlwaysValued(s.Node!)))
                Warnings.Add(ResolveSentences.MayBeReleasedEmpty(deliverable.Id, deliverable.Path));
        }

        /// <summary>
        /// #1508 (ruled by the owner, Q4 of 2026-11-26; R16) A11-011, a warning: each <c>for</c> of the deliverable's own text over
        /// a loop's <c>.items</c> (a node's or a check's, read typed) whose body writes fixed text outside every <c>if</c> on its
        /// item's <c>state</c> (<see cref="TemplateFor.FixedText"/>) writes it for the items that did not run too; said at the
        /// <c>for</c>'s line.
        /// </summary>
        private void FixedTextForEveryItem(CheckedBody body, SourceDeliverable deliverable)
        {
            foreach (var loop in body.Syntax.Fors.Where(f => f.FixedText))
            {
                var source = loop.Source.Trim();
                if (body.Reads.FirstOrDefault(r => r.Written == source && r.Line == loop.Tag.Line) is { } read
                    && (read.RootedHead ?? read.Head) is { } key && key.Split('.') is ["node" or "check", ..]
                    && read.Canonical == key + ".items")
                    Warnings.Add(ResolveSentences.FixedTextForEveryItem(deliverable.Id, key, loop.Tag.Line, deliverable.Path));
            }
        }

        /// <summary>
        /// S06-021 for each output of the deliverable's own text (a placement is the snippet's format) its format
        /// <paramref name="name"/> does not take: an object or a list in either, Markdown in <c>plaintext</c>.
        /// </summary>
        private void Reads(CheckedBody body, SourceDeliverable deliverable, string name, FormatSet formats)
        {
            foreach (var write in body.Writes)
            {
                // #1549 ruling 12 (D11): an untyped write (an interpolated string: no path, no literal) is model text no format
                // vouches for: refused in a plaintext deliverable, which reads no Markdown (a markdown_block one escapes it,
                // `Escaped`). A path that failed typing is said where it is read.
                if (write.Format is not { } format)
                {
                    if (name == "plaintext" && !write.Rendered && write.Output is { Path: null, HeadType: null })
                    {
                        Refusals.Add(DeliverableSentences.ReadsFormat(
                            deliverable.Id, name, write.Expression, "no single format", write.Output.Tag.Line, "Convert it in a node", deliverable.Path));
                    }

                    continue;
                }

                var fix = FormatTypes.Shape(format, formats) is FormatShape.Object or FormatShape.List ? "Use a renderer or a node"
                    : name == "plaintext" && TextKindOf(format, formats) is "markdown_block" or "markdown_inline" ? "Convert it in a node"
                    : null;
                if (fix is not null)
                {
                    Refusals.Add(DeliverableSentences.ReadsFormat(
                        deliverable.Id, name, write.Expression, TypeStrings.Print(format, formats), write.Output.Tag.Line, fix, deliverable.Path));
                }
                else if (name == "plaintext" && MayHoldMarkdown(format, formats))
                {
                    // #1549 ruling 12 (D11): a union with no single text kind (markdown_block | plaintext) is no more vouched for
                    // than an untyped read.
                    Refusals.Add(DeliverableSentences.ReadsFormat(
                        deliverable.Id, name, write.Expression, "no single format", write.Output.Tag.Line, "Convert it in a node", deliverable.Path));
                }
            }
        }

        /// <summary>
        /// D7: the outputs of <paramref name="body"/> (whose unit is <paramref name="self"/>, <c>null</c> for the
        /// deliverable's own text) that are escaped, in order, each Markdown snippet it places walked where it is placed
        /// and each plain-text one escaped at its placement, whole. Bounded as the units are (the snippet chain's limit).
        /// </summary>
        private static void Escapes(CheckedBody body, string? self, FormatSet formats, List<(string? Unit, string At)> escapes, int depth)
        {
            if (depth > DialectRules.NestingLimit)
                return;
            var direct = body.Units.Where(u => u.Within == self).ToList();
            int placement = 0, unit = 0;
            foreach (var write in body.Writes)
            {
                var output = write.Output;
                var at = string.Create(CultureInfo.InvariantCulture, $"{output.Tag.Line}:{output.Tag.Column}");
                if (placement < body.Placements.Count && body.Placements[placement] is { } placed
                    && output is { Pipes.Count: 0, Paths.Count: 1 } && output.Path == placed.Unit && output.Tag.Line == placed.Line)
                {
                    placement++;
                    var site = placed.Kind == "snippet" && placed.Unit.EndsWith(".content", StringComparison.Ordinal)
                        ? placed.Unit[..^".content".Length]
                        : placed.Unit;
                    var inner = unit < direct.Count && direct[unit].Site == site ? direct[unit++] : null;
                    switch (FormatTypes.TextKind(write.Format, formats))
                    {
                        case "plaintext":
                            escapes.Add((self, at));
                            break;
                        case "markdown_block" or "markdown_inline" when inner is not null:
                            Escapes(inner.Body, inner.Site, formats, escapes, depth + 1);
                            break;
                    }

                    continue;
                }

                if (!write.Rendered && Escaped(write.Format, formats))
                    escapes.Add((self, at));
            }
        }

        /// <summary>
        /// D7: whether a value of <paramref name="format"/> is escaped where it enters Markdown: plain text and data (a string,
        /// an enum, a date, a number, a boolean). #1507, 2026-11-22 (2), 3 (R10): formats fail closed, so every output is
        /// escaped as a string unless its format is known to be Markdown (<c>markdown_block</c> or <c>markdown_inline</c>, alone
        /// or with <c>null</c>), an object or a list (which S06-021 refuses) or <c>null</c> (which writes nothing): a union, a
        /// format that cannot be read, and an output that cannot be typed (<paramref name="format"/> <c>null</c>: an interpolated
        /// string) are escaped.
        /// </summary>
        private static bool Escaped(JsonNode? format, FormatSet formats) =>
            format is null || FormatTypes.Shape(format, formats) switch
            {
                FormatShape.Text => TextKindOf(format, formats) is not ("markdown_block" or "markdown_inline"),
                FormatShape.Object or FormatShape.List or FormatShape.Null => false,
                _ => true,
            };

        /// <summary>
        /// R10: the text kind of <paramref name="format"/> as <see cref="FormatTypes.Shape"/> reads a text: a text format's, or,
        /// for a union of one text format and <c>null</c> (<c>plaintext | null</c>, an item's <c>.content</c>), that format's;
        /// <c>null</c> when it cannot be said. <see cref="FormatTypes.TextKind"/> does not see through the union.
        /// </summary>
        private static string? TextKindOf(JsonNode? format, FormatSet formats)
        {
            if (FormatTypes.TextKind(format, formats) is { } kind)
                return kind;
            if (FormatTypes.Shape(format, formats) != FormatShape.Text)
                return null;
            var (schema, defs) = FormatTypes.Follow(format, FormatTypes.Defs(format), formats);
            return (schema?["anyOf"] as JsonArray)?
                .Select(member => FormatTypes.KindOf(FormatTypes.Follow(member, defs, formats).Schema))
                .FirstOrDefault(found => found != null);
        }

        /// <summary>
        /// D11: whether <paramref name="format"/> is a union (<see cref="FormatShape.Union"/>) one of whose members, at any depth
        /// of nested unions, is a Markdown text format. Each member is read through the <c>$defs</c> its union's references
        /// read (a member <c>#/$defs/…</c> is the format's own entry).
        /// </summary>
        private static bool MayHoldMarkdown(JsonNode? format, FormatSet formats) =>
            FormatTypes.Shape(format, formats) == FormatShape.Union && HoldsMarkdown(format, FormatTypes.Defs(format), formats, 0);

        /// <summary><see cref="MayHoldMarkdown"/>: whether <paramref name="node"/>, read through <paramref name="defs"/>, is a Markdown text format or a union with one among its members.</summary>
        private static bool HoldsMarkdown(JsonNode? node, JsonObject? defs, FormatSet formats, int depth)
        {
            if (depth > SourceBounds.JsonDepth)
                return false;
            var (schema, inner) = FormatTypes.Follow(node, defs, formats);
            return FormatTypes.KindOf(schema) is "markdown_block" or "markdown_inline"
                || (schema?["anyOf"] as JsonArray)?.Any(member => HoldsMarkdown(member, inner, formats, depth + 1)) == true;
        }

        /// <summary>
        /// D8: <paramref name="body"/> is of <see cref="OneValueRead"/>'s form, and its one write's format is
        /// <paramref name="format"/> by type equality. A write whose format is unknown passes only when the body was already refused (<paramref name="refused"/>: the read
        /// that failed typing is said where it is read, once); an untyped read no refusal stands for is S06-023's.
        /// </summary>
        private static bool OneValue(CheckedBody body, JsonNode? format, FormatSet formats, bool refused)
        {
            if (OneValueRead(body.Syntax) is null || body.Writes.Count != 1)
                return false;
            // A read that failed typing is already refused where it is read: the form is right, so say nothing more.
            return body.Writes[0].Format is { } written ? FormatTypes.Same(written, format, formats) : refused;
        }

        /// <summary>
        /// S06-022 (D9) for each line of a <c>plaintext</c> deliverable's own text whose first non-space character, outside
        /// a tag and past the tags that write nothing (R10), is <c>#</c>, <c>-</c>, <c>*</c> or <c>&gt;</c>, or that holds two
        /// <c>**</c> outside its tags (raw blocks and comments are text here, as they are no tags); quoted trimmed, cut to 40
        /// characters.
        /// </summary>
        private void MarkdownLines(TemplateSyntax syntax, SourceDeliverable deliverable)
        {
            var text = syntax.Text;
            var inTag = new bool[text.Length];
            var outputs = syntax.Outputs.Select(o => o.Tag.Start).ToHashSet();
            var silent = new Dictionary<int, int>();
            foreach (var tag in syntax.Tags)
            {
                var (from, to) = (Math.Clamp(tag.Start, 0, text.Length), Math.Clamp(tag.End, 0, text.Length));
                for (var i = from; i < to; i++)
                    inTag[i] = true;
                if (!outputs.Contains(tag.Start) && to > from)
                    silent[from] = to;
            }

            var (start, line) = (0, 1);
            while (start <= text.Length)
            {
                var end = text.IndexOf('\n', start);
                if (end < 0)
                    end = text.Length;
                if (WritesMarkdown(text, inTag, silent, start, end))
                {
                    var quoted = text[start..end].Trim();
                    Refusals.Add(DeliverableSentences.WritesMarkdown(
                        deliverable.Id, line, Cut(quoted), deliverable.Path));
                }

                (start, line) = (end + 1, line + 1);
            }
        }

        /// <summary>
        /// <paramref name="quoted"/> cut to at most 40 characters (UTF-16 units) on a text-element boundary, so a surrogate
        /// pair or a combined character at the cut is left out whole, never split.
        /// </summary>
        private static string Cut(string quoted)
        {
            if (quoted.Length <= QuotedLine)
                return quoted;
            var length = 0;
            while (length < quoted.Length)
            {
                var next = StringInfo.GetNextTextElementLength(quoted, length);
                if (length + next > QuotedLine)
                    break;
                length += next;
            }

            return quoted[..length];
        }

        /// <summary>
        /// Whether the line <c>[start, end)</c> of <paramref name="text"/> writes Markdown by D9. R10: the line's first
        /// character is found past spaces, tabs and the tags that write nothing (<paramref name="silent"/>: each one's start to
        /// its end; an <c>if</c>, its <c>else</c> and <c>end</c>, a <c>for</c>), so a marker an <c>if</c> opens
        /// (<c>{{ if x }}# Heading</c>) is the line's; an output's value stands before what follows it, so a tag that writes a
        /// value at the line's start is no marker.
        /// </summary>
        private static bool WritesMarkdown(string text, bool[] inTag, Dictionary<int, int> silent, int start, int end)
        {
            var first = start;
            while (first < end)
            {
                if (text[first] is ' ' or '\t')
                    first++;
                else if (silent.TryGetValue(first, out var after))
                    first = after;
                else
                    break;
            }

            if (first < end && !inTag[first] && MarkdownStarts.Contains(text[first], StringComparison.Ordinal))
                return true;

            var pairs = 0;
            for (var i = start; i + 1 < end; i++)
            {
                if (!inTag[i] && !inTag[i + 1] && text[i] == '*' && text[i + 1] == '*')
                {
                    pairs++;
                    i++;
                }
            }

            return pairs >= 2;
        }
    }
}

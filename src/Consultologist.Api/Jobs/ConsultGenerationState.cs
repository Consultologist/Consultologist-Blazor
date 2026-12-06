using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Net.ServerSentEvents;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Models;
using Consultologist.Api.Workflow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.DurableTask.Entities;
using Microsoft.Extensions.Logging;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Jobs;

public sealed class ConsultGenerationJobEntity : TaskEntity<ConsultGenerationJobState>
{
    private readonly IConsultGenerationJobIndexStore _indexStore;
    private readonly IJobOutputsBlobStore _outputsStore;
    private readonly IJobInputsBlobStore _inputsStore;
    private readonly IAccountUsageStore _usageStore;

    /// <summary>
    /// v26 (#1156, record storage 8): the storage shape a path stamps — 8 for a
    /// job whose package is at specVersion 26 (every path; the flow rows, whose
    /// body and branch name a pruned node — it has no row of its own (#1223,
    /// provenance v2026.10.9) — a document's sources and composedHash), else the
    /// value the path wrote before (6 for a node, 7 for a deliverable).
    /// </summary>
    /// v27 (#1235, record storage 9): 9 for a job whose package is at specVersion
    /// 27 — an inner flow row's per-item branches, the flow node's per-item row
    /// skipped by condition with its reason, the skipped block.
    /// v29 (#1307, record storage 10): 10 for a job whose package is at specVersion
    /// 29 — the unresolved loops, a loop row's count null until it settles with its
    /// moment and reason, the held documents.
    internal static void Stamp(ConsultGenerationJobState state, int at25) =>
        // v30 (#1341, design § 7): a 30 job is record storage 11 — paths, loop-instance rows.
        // #1506 (part 08 § 1): a 31 job is record storage 12 — rooted keys, the record beside the entity.
        state.SchemaVersion = state.PackageSpecVersion >= 31 ? 12 : state.PackageSpecVersion >= 30 ? 11 : state.PackageSpecVersion >= 29 ? 10 : state.PackageSpecVersion >= 27 ? 9 : state.PackageSpecVersion >= 26 ? 8 : at25;

    public ConsultGenerationJobEntity(IConsultGenerationJobIndexStore indexStore, IJobOutputsBlobStore outputsStore, IJobInputsBlobStore inputsStore, IAccountUsageStore usageStore, ILogger<ConsultGenerationJobEntity>? logger = null)
    {
        _indexStore = indexStore;
        _outputsStore = outputsStore;
        _inputsStore = inputsStore;
        _usageStore = usageStore;
        _logger = logger;
    }

    /// <summary>#1506 (D13): the seal's refusal is logged here; optional, so the tests' entities need none.</summary>
    private readonly ILogger<ConsultGenerationJobEntity>? _logger;

    /// <summary>
    /// #1506 (specVersion 31, area 09; part 08 §§ 1.1, 3; D13): a 31 job's record sealed: its <c>recordHash</c> and the
    /// document's length in bytes, write-once. A job below record storage 12, or not terminal, takes none; a second seal
    /// with the same hash changes nothing, and one with another hash changes nothing and is logged with both hashes.
    /// #1508 (area 11, Task 21): the first seal also writes the record's size (bytes and rows) on the job's index row, which
    /// the operator's weekly summary reads without a blob read per job; written here, in the entity, never in an orchestration.
    /// </summary>
    public async Task RecordV31Seal(ConsultGenerationV31Seal input)
    {
        var state = EnsureState();
        if (state.SchemaVersion < 12 || !IsTerminal(state.Status))
            return;

        if (state.RecordHash is { } sealedHash)
        {
            if (!string.Equals(sealedHash, input.RecordHash, StringComparison.Ordinal))
            {
                _logger?.LogWarning(
                    "V31 record seal refused: the job is sealed already. JobId={JobId}, RecordHash={RecordHash}, Offered={Offered}",
                    state.JobId, sealedHash, input.RecordHash);
            }

            return;
        }

        state.RecordHash = input.RecordHash;
        state.RecordBytes = input.Bytes;
        state.RecordRows = input.Rows;
        State = state;
        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    public async Task Initialize(ConsultGenerationJobInitialize input)
    {
        // #1506 (final review F1): a sealed-shape job is frozen; a late seed changes nothing.
        if (Frozen(State))
            return;

        Seed(input);

        await _indexStore.UpsertAsync(State.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v10 (#496, package-format-v10-design.md § 5): the boundary. A job whose
    /// package has classifiers was initialised deciding — no blocks, the
    /// count not yet known — and this is the one signal that decides: the
    /// fire set, the skipped set with each condition's sentence, the pruned
    /// nodes, the block skeleton, the count. Write-once, first-writer-wins:
    /// #176's rule with the moment moved, never the rule.
    /// </summary>
    public async Task Decide(ConsultGenerationDecision input)
    {
        var state = EnsureState();

        if (state.DecidedAtUtc != null || state.StartFailure != null)
        {
            return;
        }

        state.TotalBlockCount = input.Items.Count;
        foreach (var item in input.Items)
        {
            state.GetOrAddBlock(item["id"], item.GetValueOrDefault("name", item["id"]));
        }

        state.Nodes = input.Nodes?.ToList() ?? state.Nodes;
        state.ItemSteps = input.ItemSteps?.ToList() ?? state.ItemSteps;
        state.Collections = input.Collections?.ToList() ?? state.Collections;
        state.SkippedDocuments = input.SkippedDocuments?.ToList();
        state.ExcludedMacros = input.ExcludedMacros?.ToList() ?? state.ExcludedMacros;
        state.Classifications = input.Classifications?.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        state.DecidedAtUtc = input.DecidedAtUtc;
        state.History.Add(new JobHistoryEvent(
            "decided",
            input.Results is { Count: > 0 }
                ? $"Decided: {input.Items.Count} sections in {input.Results.Count} documents"
                : $"Decided: {input.Items.Count} sections",
            null,
            input.DecidedAtUtc));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v29 (#1303, design § 1.2): a loop over a node's value settles — its
    /// blocks added, its roster appended, the total re-written, the loop row's
    /// count and moment stamped. Once per loop: a replayed call, or one after
    /// the job failed or ended, finds nothing to do. #176's rule holds — the
    /// total is the stored scalar, re-written here, never derived.
    /// </summary>
    public async Task ResolveLoop(ConsultGenerationLoopResolution input)
    {
        var state = EnsureState();

        if (state.UnresolvedLoops is null
            || !state.UnresolvedLoops.Contains(input.LoopId, StringComparer.Ordinal)
            || state.StartFailure != null
            || state.Status is ConsultGenerationJobStatuses.Completed or ConsultGenerationJobStatuses.Failed or ConsultGenerationJobStatuses.Cancelled)
        {
            return;
        }

        foreach (var block in input.Blocks)
        {
            state.GetOrAddBlock(block.Id, block.Name);
        }

        state.TotalBlockCount = input.Total;
        var label = state.Nodes?.FirstOrDefault(node => string.Equals(node.Id, input.LoopId, StringComparison.Ordinal))?.Label ?? input.LoopId;

        // v30 (#1341): one instance of a nested loop — its blocks, its roster (ids are
        // paths, unique across instances), the total and (storage 11) its row; the loop
        // stays unresolved. A failed instance records its row and sentence only.
        if (input.Path is { } path)
        {
            state.LoopInstances ??= new List<ConsultLoopInstanceRow>();
            state.LoopInstances.Add(new ConsultLoopInstanceRow(
                input.LoopId, path, input.Failure is null ? input.Items.Count : null, input.ResolvedAtUtc, input.Reason, input.Failure));

            if (input.Failure is null)
            {
                state.Collections ??= new List<ConsultCollectionRoster>();
                state.Collections.Add(new ConsultCollectionRoster(input.Collection, input.Items));
            }

            state.History.Add(new JobHistoryEvent(
                input.Failure is null ? "loop-resolved" : "loop-failed",
                input.Failure is { } instanceFailure ? $"{label} ({path}): {instanceFailure}"
                    : input.Reason is { } instanceReason ? $"{label} ({path}): {instanceReason}"
                    : $"{label} ({path}): {input.Items.Count} {(input.Items.Count == 1 ? "item" : "items")}",
                null,
                input.ResolvedAtUtc));
            State = state;
            await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
            return;
        }

        // A nested loop's last call carries every instance's items; its rosters are already in.
        if (input.Settled != true)
        {
            state.Collections ??= new List<ConsultCollectionRoster>();
            state.Collections.Add(new ConsultCollectionRoster(input.Collection, input.Items));
        }

        state.UnresolvedLoops.Remove(input.LoopId);

        if (state.Nodes?.FindIndex(node => string.Equals(node.Id, input.LoopId, StringComparison.Ordinal)) is { } at and >= 0)
        {
            state.Nodes[at] = state.Nodes[at] with { Count = input.Items.Count, ResolvedAtUtc = input.ResolvedAtUtc, Reason = input.Reason };
        }

        state.History.Add(new JobHistoryEvent(
            "loop-resolved",
            input.Reason is { } reason
                ? $"{label}: {reason}"
                : $"{label}: {input.Items.Count} {(input.Items.Count == 1 ? "item" : "items")}",
            null,
            input.ResolvedAtUtc));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v10 (#496): a job that ends in the deciding stage — a classifier that
    /// failed, or a fire set that came back empty after classification. Born
    /// Failed the way #434's record is (StartFailure set, FailureError null,
    /// a stated zero), with the kind saying which, and the classifier values
    /// on the record because a declared value is printable.
    /// </summary>
    public async Task RecordDecisionFailure(ConsultGenerationDecisionFailure input)
    {
        var state = EnsureState();

        if (ConsultGenerationJobEntity.IsTerminal(state.Status))
        {
            return;
        }

        state.Status = ConsultGenerationJobStatuses.Failed;
        state.StartFailure = input.Reason;
        state.DecisionFailureKind = input.Kind;
        state.FailureStack ??= input.FailureStack;
        state.Classifications = input.Classifications?.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        state.SkippedDocuments ??= input.SkippedDocuments?.ToList();
        Stamp(state, 7);
        state.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent(
            "failure",
            input.Kind == ConsultGenerationDecisionFailureKinds.NothingApplied ? "No document applies after classification" : "Could not decide what to produce",
            input.Reason,
            DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #434: a well-formed, authorized request met a package whose conditions
    /// left nothing to produce. The row exists so the operator has something
    /// to point at; nothing ran and nothing was spent, so it is born terminal
    /// — Failed, with <see cref="ConsultGenerationJobState.StartFailure"/>
    /// saying why and <see cref="ConsultGenerationJobState.FailureError"/>
    /// left null, which is how a reader tells "failed at start" from "ran and
    /// failed". Its own operation for the reason <see cref="Cancel"/> is:
    /// one signal, one write, no orchestration to order it against.
    /// </summary>
    public async Task RecordStartFailure(ConsultGenerationJobStartFailure input)
    {
        // #1506 (final review F1): a terminal job at storage 12 is frozen.
        if (Frozen(State))
            return;

        Seed(input.Initialize);

        var state = State;
        state.Status = ConsultGenerationJobStatuses.Failed;
        state.StartFailure = input.Reason;
        // The record's own storage shape is the current one, as a job that
        // ran stamps at its first document; nothing here will stamp it later.
        Stamp(state, 7);
        state.CompletedAtUtc = DateTimeOffset.UtcNow;
        // #1503: a 31 job refused at its start (its load, its account or its inputs) did not start; 5–30 keep their line.
        state.History.Add(new JobHistoryEvent(
            "failure", input.Initialize.PackageSpecVersion >= 31 ? "Not started" : "No document applies", input.Reason, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    private void Seed(ConsultGenerationJobInitialize input)
    {
        // Untouched state is told by the missing JobId, NOT by an empty block
        // map: a deciding job legitimately has no blocks until the boundary,
        // and Initialize is called twice — the starter's rich signal first,
        // then the orchestrator's sparse one. Testing Blocks.Count meant the
        // second call re-created the state and silently dropped everything
        // only the starter stamps (title, tags, spec version, inputs blob,
        // macro choices) on every deciding job (#623 found it live).
        if (State == null || string.IsNullOrWhiteSpace(State.JobId))
        {
            State = ConsultGenerationJobState.Create(input.JobId, input.AppUserId, input.Items);
        }
        else
        {
            State.JobId = string.IsNullOrWhiteSpace(State.JobId) ? input.JobId : State.JobId;
            State.AppUserId = string.IsNullOrWhiteSpace(State.AppUserId) ? input.AppUserId : State.AppUserId;

            if (State.CreatedAtUtc == default)
            {
                State.CreatedAtUtc = DateTimeOffset.UtcNow;
            }

            if (State.TotalBlockCount == 0)
            {
                State.TotalBlockCount = input.Items.Count;
            }

            foreach (var item in input.Items)
            {
                State.GetOrAddBlock(item["id"], item.GetValueOrDefault("name", item["id"]));
            }
        }

        State.WorkflowPackage ??= input.WorkflowPackage;
        State.EffectiveInputHash ??= input.EffectiveInputHash;
        State.ItemSteps ??= input.ItemSteps?.ToList();
        State.Nodes ??= input.Nodes?.ToList();
        State.Collections ??= input.Collections?.ToList();
        // v29 (#1303): written once; ResolveLoop removes each loop as it settles.
        State.UnresolvedLoops ??= input.UnresolvedLoops?.ToList();
        State.EffectiveInputHashVersion ??= input.EffectiveInputHashVersion;
        State.CatalogRef ??= input.CatalogRef;
        State.FormatsRef ??= input.FormatsRef;
        State.PackageFormatRef ??= input.PackageFormatRef;
        State.ProvenanceRef ??= input.ProvenanceRef;
        State.Terminology ??= input.Terminology;
        State.TerminologyServerRef ??= input.TerminologyServerRef;
        State.TerminologyServerRelease ??= input.TerminologyServerRelease;
        State.ApiHost ??= input.ApiHost;
        State.EngineCommit ??= input.EngineCommit;
        State.EngineRelease ??= input.EngineRelease;
        State.InputsBlob ??= input.InputsBlob;
        State.RerunBaseline ??= input.RerunBaseline;
        State.Source ??= input.Source;
        State.ScheduledAtUtc ??= input.ScheduledAtUtc;
        State.PackageSpecVersion ??= input.PackageSpecVersion;
        // v26 (#1156, record storage 8): a 26 job's record is at 8 from its
        // creation — never 2, 6 or 7 — so a reader trusts the 26 rows at once.
        if (State.PackageSpecVersion >= 26)
        {
            State.SchemaVersion = State.PackageSpecVersion >= 31 ? 12 : State.PackageSpecVersion >= 30 ? 11 : State.PackageSpecVersion >= 29 ? 10 : State.PackageSpecVersion >= 27 ? 9 : 8;
        }
        State.PackageTitle ??= input.PackageTitle;
        State.PackageTags ??= input.PackageTags?.ToList();
        State.InputOrigins ??= input.InputOrigins?.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.Ordinal);
        State.InputDocumentOrigins ??= input.InputDocumentOrigins?.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToList(),
            StringComparer.Ordinal);
        State.ResolvedInputTypes ??= input.ResolvedInputTypes?.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.Ordinal);
        State.AcknowledgedShortInputs ??= input.AcknowledgedShortInputs?.ToList();
        State.SkippedDocuments ??= input.SkippedDocuments?.ToList();
        State.MacroChoices ??= input.MacroChoices?.ToDictionary(
            pair => pair.Key,
            pair => pair.Value,
            StringComparer.Ordinal);
        State.ExcludedMacros ??= input.ExcludedMacros?.ToList();
        // #1503 (specVersion 31): the header as the start read it; RecordV31Header fills what is still unset.
        State.ResolveHash ??= input.ResolveHash;
        State.LockHash ??= input.LockHash;
        State.Limits ??= input.Limits?.ToDictionary(member => member.Key, member => member.Value!.GetValue<int>(), StringComparer.Ordinal);
        State.StartedAtUtc ??= input.StartedAtUtc;
        // #1506 (part 08 § 3.1): each input's hash, for the header's inputs; written once.
        State.InputHashes ??= input.InputHashes?.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        // #1505 (D15): the signature block by id and how it was chosen, written once, together.
        if (State.SignatureBlockId == null && State.SignatureChosen == null)
        {
            State.SignatureBlockId = input.SignatureBlockId;
            State.SignatureChosen = input.SignatureChosen;
        }

        // v10 (#496): a job that starts deciding has no count yet — the
        // boundary stamps it. Every other job is decided at start, as it always
        // was; the date is what a reader tells the two apart by.
        if (input.Deciding == true)
        {
            State.Deciding ??= true;
        }
        else
        {
            State.DecidedAtUtc ??= State.CreatedAtUtc;
        }

        // #157: a future schedule shows as Scheduled until MarkRunning; entities
        // run exactly once per signal, so the wall clock is safe here.
        if (State.Status == ConsultGenerationJobStatuses.Queued
            && State.ScheduledAtUtc is { } scheduledAt
            && scheduledAt > DateTimeOffset.UtcNow)
        {
            State.Status = ConsultGenerationJobStatuses.Scheduled;
        }
    }

    public async Task MarkRunning()
    {
        var state = EnsureState();

        // #202: the cancel race. Terminating the orchestration does not
        // un-schedule a timer that has already fired, so a cancel landing in
        // that window would otherwise be walked back to Running here — and the
        // job would run after the user was told it would not. Terminal is
        // terminal; the orchestration is being torn down regardless.
        if (IsTerminal(state.Status))
        {
            return;
        }

        state.Status = ConsultGenerationJobStatuses.Running;
        state.StartedAtUtc ??= DateTimeOffset.UtcNow;
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #1505 (specVersion 31, area 08; part 06 § 8; part 09 § 3.8): a 31 job that succeeded enters delivering, from running
    /// only (a replay's second call, or a job already finalised, changes nothing). Not terminal: <see cref="FinalizeJob"/>
    /// completes it when delivery ends.
    /// </summary>
    public async Task MarkDelivering()
    {
        var state = EnsureState();
        if (state.Status != ConsultGenerationJobStatuses.Running)
        {
            return;
        }

        state.Status = ConsultGenerationJobStatuses.Delivering;
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #1503 (specVersion 31, area 06; part 08 § 3; part 09 § 1.2 step 6): a 31 job's header, recorded by its orchestration
    /// once, before any node runs: the <c>resolveHash</c> and <c>lockHash</c> it runs, the limits in force, and when its
    /// orchestration started (the job limit is timed from it). The start's <c>Initialize</c> records the same hashes and
    /// limits (the orchestration input carries what the start read); each member is written once, by whichever comes
    /// first, so a second call (a replay's, say) changes nothing.
    /// </summary>
    /// <remarks>
    /// #1506 (area 09; part 08 §§ 3, 8.1; R4): the orchestration calls it a second time once the run's inputs are loaded,
    /// before any node runs, with <c>versionsRan</c> (worked out in the activity) and the run facts the package reads;
    /// each is written once too.
    /// </remarks>
    public void RecordV31Header(ConsultGenerationV31Header input)
    {
        var state = EnsureState();
        // #1506 (final review F1): a terminal job at storage 12 is frozen.
        if (Frozen(state))
            return;
        state.ResolveHash ??= input.ResolveHash;
        state.LockHash ??= input.LockHash;
        if (input.Limits != null)
            state.Limits ??= new Dictionary<string, int>(input.Limits, StringComparer.Ordinal);
        state.StartedAtUtc ??= input.StartedAtUtc;
        state.VersionsRan ??= (System.Text.Json.Nodes.JsonObject?)input.VersionsRan?.DeepClone();
        state.RunFacts ??= (System.Text.Json.Nodes.JsonObject?)input.RunFacts?.DeepClone();
        State = state;
    }

    /// <summary>
    /// #1503 (specVersion 31, area 06; D12): a 31 job's progress: one finished row (its key and state) or, with no state, one
    /// decision. Counts and the current key only; the rows themselves are area 09's.
    /// </summary>
    /// <remarks>
    /// #1506 (area 09; D12): the stored recorder counts a round's rows at once (<see cref="RecordV31Rows"/>); this operation
    /// stays for the histories in flight that signal it.
    /// </remarks>
    public void RecordV31Progress(ConsultGenerationV31Progress input)
    {
        var state = EnsureState();
        Count(state.V31Progress ??= new ConsultV31ProgressState(), input);
        State = state;
    }

    /// <summary>
    /// #1506 (specVersion 31, area 09; D12; R14): a round of a 31 job's rows, once they are stored: each counted as
    /// <see cref="RecordV31Progress"/> counts one, in order, and the round's tokens added to the job's
    /// (<see cref="ConsultV31ProgressState.Tokens"/>), from which <see cref="FinalizeJob"/> writes the usage row. Keys,
    /// states and counts only.
    /// </summary>
    public void RecordV31Rows(ConsultGenerationV31Rows input)
    {
        var state = EnsureState();
        var progress = state.V31Progress ??= new ConsultV31ProgressState();
        foreach (var row in input.Rows ?? [])
            Count(progress, row);
        // #1506 (final review F1, M2): the header's tokens are frozen with the job; counts are not header members.
        if (input.Tokens is { } tokens && !Frozen(state))
        {
            progress.Tokens = progress.Tokens is { } sum
                ? new ConsultGenerationV31Tokens(sum.Input + tokens.Input, sum.Output + tokens.Output, sum.Total + tokens.Total)
                : tokens;
        }

        State = state;
    }

    private static void Count(ConsultV31ProgressState progress, ConsultGenerationV31Progress input)
    {
        if (input.State is { } rowState)
        {
            progress.Rows++;
            progress.States[rowState] = progress.States.GetValueOrDefault(rowState) + 1;
            progress.CurrentKey = input.Key;
        }
        else
        {
            progress.Decisions++;
        }
    }

    public async Task CompleteBlock(BlockGenerationResult result)
    {
        var state = EnsureState();
        var block = state.GetOrAddBlock(result.BlockId, result.BlockName);
        block.Status = ConsultGenerationBlockStatuses.Completed;
        block.GeneratedText = result.GeneratedText ?? string.Empty;
        block.Error = null;
        block.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent("success", $"Section completed: {result.BlockName}", null, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v6: stores the result aggregator's rendered output — the assembled
    /// document that IS the deliverable (package-format-v6-design.md § 4).
    /// </summary>
    public async Task CompleteDocument(string text)
    {
        var state = EnsureState();
        Stamp(state, 6);
        state.AssembledDocument = text;
        state.History.Add(new JobHistoryEvent("success", "Assembled document produced.", null, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v7: stores one deliverable's rendered output (package-format-v7.md).
    /// Upsert keyed by ResultId, ordered by Ordinal; v6's CompleteDocument and
    /// AssembledDocument are untouched — the two shapes never mix in one record.
    /// </summary>
    public async Task CompleteResultDocument(ConsultGenerationResultDocument input)
    {
        var state = EnsureState();
        Stamp(state, 7);
        state.AssembledDocuments ??= new List<ConsultGenerationResultDocumentState>();
        state.AssembledDocuments.RemoveAll(d => d.ResultId == input.ResultId);
        // v29 (#1305): released — no longer held.
        state.HeldDocuments?.RemoveAll(d => d.ResultId == input.ResultId);
        state.AssembledDocuments.Add(new ConsultGenerationResultDocumentState
        {
            ResultId = input.ResultId,
            Label = input.Label,
            Text = input.Text,
            Ordinal = input.Ordinal,
            // v11 #513: null when nothing was appended — the control's bytes.
            Appended = input.Appended is { Count: > 0 } ? new List<ConsultAppendedEntry>(input.Appended) : null,
            // v11 #516: only true or null, never false.
            Unsigned = input.Unsigned == true ? true : null,
            // v26 (#1155): null below 26.
            ComposedHash = input.ComposedHash,
            Sources = input.Sources is { Count: > 0 } ? new List<string>(input.Sources) : null
        });
        state.AssembledDocuments.Sort((a, b) => a.Ordinal.CompareTo(b.Ordinal));
        state.History.Add(new JobHistoryEvent("success", $"Assembled document produced: {input.Label}", null, DateTimeOffset.UtcNow));
        if (input.Unsigned == true)
        {
            // v11 #516 § 5: said by name — the document is the work; the
            // signature is a block on it, and none was chosen.
            state.History.Add(new JobHistoryEvent(
                "unsigned",
                $"Produced unsigned: {input.Label} — signature requested by the package; none chosen on the profile",
                null,
                DateTimeOffset.UtcNow));
        }
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// v29 (#1305, design § 4; #1194): a deliverable composed — its row written
    /// now, with the composed hash and sources and no text, the named state
    /// "composed, held on its check" until release moves it. Called again at job
    /// end for one still held, with the reason. Upsert by result id; nothing on a
    /// job that already ended.
    /// </summary>
    public void MarkDeliverableComposed(ConsultHeldDocument input)
    {
        var state = EnsureState();

        if (state.Status is ConsultGenerationJobStatuses.Completed or ConsultGenerationJobStatuses.Failed or ConsultGenerationJobStatuses.Cancelled)
        {
            return;
        }

        state.HeldDocuments ??= new List<ConsultHeldDocument>();
        var first = !state.HeldDocuments.Any(d => d.ResultId == input.ResultId);
        state.HeldDocuments.RemoveAll(d => d.ResultId == input.ResultId);
        state.HeldDocuments.Add(input);
        state.HeldDocuments.Sort((a, b) => a.Ordinal.CompareTo(b.Ordinal));

        if (input.Reason is { } reason)
        {
            state.History.Add(new JobHistoryEvent("held", $"{input.Label} was composed but held: {reason}", null, input.ComposedAtUtc));
        }
        else if (first)
        {
            state.History.Add(new JobHistoryEvent("composed", $"{input.Label} composed; released once its reads and check settle", null, input.ComposedAtUtc));
        }

        State = state;
    }

    /// <summary>
    /// v12 #624 (design § 13): one deliverable refused by its check — the
    /// third state beside produced and skipped. Upsert by ResultId (a replay
    /// re-signals identically); the history names the package's sentence.
    /// </summary>
    public void RecordFailedDocument(ConsultFailedDocument input)
    {
        var state = EnsureState();
        Stamp(state, 7);
        state.FailedDocuments ??= new List<ConsultFailedDocument>();
        state.FailedDocuments.RemoveAll(d => d.ResultId == input.ResultId);
        state.FailedDocuments.Add(input);
        // v29 (#1305): settled by its check — no longer held.
        state.HeldDocuments?.RemoveAll(d => d.ResultId == input.ResultId);
        state.History.Add(new JobHistoryEvent(
            "failure",
            $"Document refused by its check: {input.Label} — {input.Reason}",
            null,
            DateTimeOffset.UtcNow));
        State = state;
    }

    public async Task FailBlock(BlockGenerationResult result)
    {
        var state = EnsureState();
        var block = state.GetOrAddBlock(result.BlockId, result.BlockName);
        block.Status = ConsultGenerationBlockStatuses.Failed;
        block.GeneratedText = null;
        block.Error = string.IsNullOrWhiteSpace(result.Error) ? "Section generation failed." : result.Error;
        block.ErrorStack = result.ErrorStack;
        block.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent("failure", $"Section failed: {result.BlockName}", block.Error, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// One forEach instance completed: records the per-item node output (composite
    /// "nodeId:itemId" key, per-item provenance hashes) and the item's chain
    /// progress — the fields section-prose-step events are synthesized from.
    /// </summary>
    public void MarkNodeItemCompleted(ConsultGenerationNodeItemUpdate input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        var output = state.GetOrAddNodeOutput(WorkflowItemPath.Key(input.NodeId, input.ItemId), input.Label);
        output.NodeId = input.NodeId;
        output.ItemId = input.ItemId;
        output.Status = ConsultGenerationNodeStatuses.Completed;
        output.Concepts = input.Concepts?.ToList();
        output.InputHash = input.InputHash;
        output.OutputHash = input.OutputHash;
        output.HashVersion = input.HashVersion;
        output.Tokens = input.Tokens;
        output.StartedAtUtc = input.NodeStartedAtUtc;
        output.DurationMs = input.DurationMs;
        output.CompletedAtUtc = DateTimeOffset.UtcNow;

        // #980: a fanned custom node's item is an unattested custom output too —
        // the record says so per item, as it does per node (#760).
        if (input.Unattested == true)
        {
            output.Unattested = true;
            output.CustomSchemaHash = input.CustomSchemaHash;
            output.CustomAgent = input.CustomAgent;
        }

        // v25 (B4 #1003): the reply's validation, when its format validates.
        if (input.Validation != null)
        {
            output.Validation = input.Validation;
        }

        // v30 (#1343): a let's row names its producer.
        if (input.Producer != null)
        {
            output.Producer = input.Producer;
        }

        // v25 (B5 #1004): the completion's record, per item as per node.
        CopyCompletion(output, input.AgentOutputHash, input.Appended, input.Excluded);

        if (input.Pass != true)
        {
            // #1366: at record storage 11 an item's progress is its loop's — keyed by the collection too.
            var progress = state.GetOrAddItemProgress(ConsultItemProgressKeys.Of(state.SchemaVersion, state.Nodes, input.NodeId, input.ItemId), input.ItemId, input.ItemName);
            progress.Step = input.NodeId;
            progress.CompletedStepCount = input.CompletedChainCount;
            progress.TotalStepCount = input.TotalChainCount;
        }

        State = state;
    }

    /// <summary>
    /// v30 (#1342, design § 3.4, record storage 11): a for stopped — in ONE call, every
    /// item it did not run gets its row (loop:item, Skipped, the reason) and its blocks
    /// skipped with that reason, and the loop's row names why it stopped. The count is
    /// never touched (the list's length stands), so count-resolved never fires twice.
    /// </summary>
    public async Task StopLoop(ConsultGenerationLoopStopped input)
    {
        var state = EnsureState();
        Stamp(state, 6);
        var now = DateTimeOffset.UtcNow;

        foreach (var item in input.NotRun)
        {
            var row = state.GetOrAddNodeOutput(WorkflowItemPath.Key(input.LoopId, item.ItemId), input.Label);
            row.NodeId = input.LoopId;
            row.ItemId = item.ItemId;
            row.Status = ConsultGenerationNodeStatuses.Skipped;
            row.Reason = item.Reason;
            row.CompletedAtUtc = now;

            foreach (var blockId in item.BlockIds)
            {
                var block = state.GetOrAddBlock(blockId, item.ItemName);
                block.Status = ConsultGenerationBlockStatuses.Skipped;
                block.GeneratedText = null;
                block.Error = null;
                block.Reason = item.Reason;
                block.CompletedAtUtc = now;
            }
        }

        if (input.Path is { } path)
        {
            if (state.LoopInstances is { } rows && rows.FindIndex(row => row.LoopId == input.LoopId && row.Path == path) is var at && at >= 0)
            {
                rows[at] = rows[at] with { Stopped = input.Stopped, StopReason = input.StopReason };
            }
        }
        else if (state.Nodes is { } nodes)
        {
            state.Nodes = nodes
                .Select(node => node.Id == input.LoopId ? node with { Stopped = input.Stopped, StopReason = input.StopReason } : node)
                .ToList();
        }

        var subject = input.Path is { } instancePath ? $"{input.Label} ({instancePath})" : input.Label;
        state.History.Add(new JobHistoryEvent(
            "loop-stopped",
            input.NotRun.Count == 0
                ? $"{subject}: {input.StopReason}"
                : $"{subject}: {input.StopReason}; {input.NotRun.Count} {(input.NotRun.Count == 1 ? "item" : "items")} not run",
            null,
            now));
        State = state;

        if (input.NotRun.Any(item => item.BlockIds.Count > 0))
        {
            await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
        }
    }

    /// <summary>
    /// v30 (#1342, design § 3.1, § 3.3, record storage 11): a while stopped — its row
    /// names how many passes it ran, why it stopped and the sentence (the bound's is a
    /// named state: "stopped at its bound of N; the check never stopped holding"); the
    /// history says so. The count of blocks does not move: a while is one block.
    /// </summary>
    public void SettleWhile(ConsultGenerationWhileSettled input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        // v30 (#1342 B3c, decided 2026-11-10): a while inside a for's item — its instance's row.
        if (input.Path is { } path)
        {
            state.LoopInstances ??= new List<ConsultLoopInstanceRow>();
            state.LoopInstances.Add(new ConsultLoopInstanceRow(
                input.WhileId, path, null, input.StoppedAtUtc, Passes: input.Passes, Stopped: input.Stopped, StopReason: input.Reason));
            state.History.Add(new JobHistoryEvent(
                "while-stopped",
                $"{input.Label} ({path}): {input.Passes} {(input.Passes == 1 ? "pass" : "passes")}, {input.Reason}",
                null,
                input.StoppedAtUtc));
            State = state;
            return;
        }

        if (state.Nodes is { } nodes)
        {
            state.Nodes = nodes
                .Select(node => node.Id == input.WhileId
                    ? node with { Passes = input.Passes, Stopped = input.Stopped, StopReason = input.Reason }
                    : node)
                .ToList();
        }

        state.History.Add(new JobHistoryEvent(
            "while-stopped",
            $"{input.Label}: {input.Passes} {(input.Passes == 1 ? "pass" : "passes")}, {input.Reason}",
            null,
            input.StoppedAtUtc));
        State = state;
    }

    private static void CopyCompletion(
        ConsultNodeOutputState row, string? agentOutputHash, IReadOnlyList<ConsultAppendedEntry>? appended, IReadOnlyList<ConsultNodeExclusion>? excluded)
    {
        if (agentOutputHash != null)
        {
            row.AgentOutputHash = agentOutputHash;
        }

        if (appended is { Count: > 0 })
        {
            row.Appended = appended.ToList();
        }

        if (excluded is { Count: > 0 })
        {
            row.Excluded = excluded.ToList();
        }
    }

    public void MarkNodeCompleted(ConsultGenerationNodeUpdate input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        var node = state.GetOrAddNodeOutput(input.NodeId, input.Label);
        node.Status = ConsultGenerationNodeStatuses.Completed;
        node.Concepts = input.Concepts?.ToList();
        node.InputHash = input.InputHash;
        node.OutputHash = input.OutputHash;
        node.HashVersion = input.HashVersion;
        node.Tokens = input.Tokens;
        node.StartedAtUtc = input.NodeStartedAtUtc;
        node.DurationMs = input.DurationMs;
        node.CompletedAtUtc = DateTimeOffset.UtcNow;

        // v12 #624: a check's verdict and its evidence — its own slots, not
        // Concepts, which FinalizeJob sheds to the outputs blob.
        if (input.Check != null)
        {
            node.CheckPassed = input.Check.Passed;
            node.CheckUncovered = input.Check.Uncovered?.ToList();
            node.CheckUntested = input.Check.Untested?.ToList();
        }

        // v10 (#496): a classifier's answer, a declared value — on the node
        // and in the job's classifications, which the boundary reads.
        if (input.Classification != null)
        {
            node.Classification = input.Classification;
            state.Classifications ??= new Dictionary<string, string>(StringComparer.Ordinal);
            state.Classifications[input.NodeId] = input.Classification;
        }

        // #760 (custom tier): mark an unattested custom output + its provenance.
        if (input.Unattested == true)
        {
            node.Unattested = true;
            node.CustomSchemaHash = input.CustomSchemaHash;
            node.CustomAgent = input.CustomAgent;
        }

        // v25 (B4 #1003): the reply's validation, when its format validates.
        if (input.Validation != null)
        {
            node.Validation = input.Validation;
        }

        // v30 (#1343): a let's row names its producer.
        if (input.Producer != null)
        {
            node.Producer = input.Producer;
        }

        // v25 (B5 #1004, design § 6): the reply's digest, what was appended
        // and what was excluded — only when the update carries them.
        CopyCompletion(node, input.AgentOutputHash, input.Appended, input.Excluded);

        state.CompletedStageCount = input.CompletedNodeCount;
        state.TotalStageCount = input.TotalNodeCount;
        state.History.Add(new JobHistoryEvent("success", input.Label, null, DateTimeOffset.UtcNow));
        State = state;
    }

    /// <summary>
    /// v26 (#1154, design § 1.5): a flow node that took no branch — its row
    /// Skipped with the reason, the counts moved on; the branch "none" rides
    /// its descriptor in the nodes snapshot. No block, no hash, no failure.
    /// </summary>
    public void MarkNodeSkipped(ConsultGenerationNodeSkip input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        var node = state.GetOrAddNodeOutput(input.NodeId, input.Label);
        node.Status = ConsultGenerationNodeStatuses.Skipped;
        node.CompletedAtUtc = DateTimeOffset.UtcNow;

        state.CompletedStageCount = input.CompletedNodeCount;
        state.TotalStageCount = input.TotalNodeCount;
        state.History.Add(new JobHistoryEvent("skipped", input.Label, input.Reason, DateTimeOffset.UtcNow));
        State = state;
    }

    /// <summary>
    /// v27 (#1235, design § 1.4, § 2, record storage 9): an if/case inside a loop
    /// took no branch for one item — its per-item row (nodeId:itemId) Skipped
    /// with the reason, the condition's text; the counts do not move (the row
    /// is one item of a fanned node, as an item's completion is). No hash, no
    /// failure; the item's block is skipped beside it (SkipBlock).
    /// </summary>
    public void MarkNodeItemSkipped(ConsultGenerationNodeItemSkip input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        var output = state.GetOrAddNodeOutput(WorkflowItemPath.Key(input.NodeId, input.ItemId), input.Label);
        output.NodeId = input.NodeId;
        output.ItemId = input.ItemId;
        output.Status = ConsultGenerationNodeStatuses.Skipped;
        output.Reason = input.Reason;
        output.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent("skipped", $"{input.Label} ({input.ItemId})", input.Reason, DateTimeOffset.UtcNow));
        State = state;
    }

    /// <summary>
    /// v27 (#1235, design § 2, record storage 9): the branch an inner if/case took
    /// for one item — written onto its flow row's branches map as the items
    /// decide (the row is complete when the loop completes); a row never
    /// carries both branch and branches.
    /// </summary>
    public void RecordFlowBranch(ConsultGenerationFlowBranch input)
    {
        var state = EnsureState();
        Stamp(state, 6);

        if (state.Nodes is { } nodes)
        {
            state.Nodes = nodes
                .Select(node => node.Id == input.FlowId
                    ? node with
                    {
                        Branches = new Dictionary<string, string>(node.Branches ?? new Dictionary<string, string>(StringComparer.Ordinal), StringComparer.Ordinal)
                        {
                            [input.ItemId] = input.Branch,
                        },
                    }
                    : node)
                .ToList();
        }

        State = state;
    }

    /// <summary>
    /// v27 (#1235, design § 1.4; decided 2026-10-29): the item's block when an
    /// inner if/case skipped the item — a named state, Skipped, with the reason;
    /// no text, no error; progress counts it as done.
    /// </summary>
    public async Task SkipBlock(ConsultGenerationBlockSkip input)
    {
        var state = EnsureState();
        var block = state.GetOrAddBlock(input.BlockId, input.BlockName);
        block.Status = ConsultGenerationBlockStatuses.Skipped;
        block.GeneratedText = null;
        block.Error = null;
        block.Reason = input.Reason;
        block.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent("skipped", $"Section skipped: {input.BlockName}", input.Reason, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    public async Task MarkNodeFailed(ConsultGenerationNodeFailure input)
    {
        var state = EnsureState();
        // #1506 (final review F1): a terminal job at storage 12 is frozen (a 5–30 job is as it was).
        if (Frozen(state))
            return;

        Stamp(state, 6);

        var node = state.GetOrAddNodeOutput(input.NodeId, input.Label);
        node.Status = ConsultGenerationNodeStatuses.Failed;
        node.Error = input.Error;
        node.ErrorType = input.ErrorType;
        node.ErrorStack = input.ErrorStack;
        node.CompletedAtUtc = DateTimeOffset.UtcNow;

        state.AnalysisStatus = input.Status;
        state.AnalysisError = input.Error;
        // #639: the node that failed the job carries the consult's stack too.
        state.FailureStack ??= input.ErrorStack;
        state.History.Add(new JobHistoryEvent("failure", input.Label, input.Error, DateTimeOffset.UtcNow));

        // The orchestrator holds the graph, so it computes the unreached set; skipped
        // nodes get entries and Skipped status here.
        foreach (var skipped in input.SkippedNodes)
        {
            var skippedNode = state.GetOrAddNodeOutput(skipped.Id, skipped.Label);
            skippedNode.Status = ConsultGenerationNodeStatuses.Skipped;
            state.History.Add(new JobHistoryEvent("skipped", skipped.Label, null, DateTimeOffset.UtcNow));
        }

        foreach (var block in state.Blocks.Values.OrderBy(b => b.Id, StringComparer.Ordinal))
        {
            state.History.Add(new JobHistoryEvent("skipped", $"Section not reached: {block.Name}", null, DateTimeOffset.UtcNow));
        }

        state.Status = ConsultGenerationJobStatuses.Failed;
        state.CompletedAtUtc = DateTimeOffset.UtcNow;
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #1503 (part 09 § 3.6, S09-018; D9): the job waits behind a drain — its start parked its orchestration, or its
    /// orchestration met the drain after its schedule wait. A job already running or ended is left as it is.
    /// </summary>
    public async Task MarkWaitingForUpdate()
    {
        var state = EnsureState();
        if (state.Status is not (ConsultGenerationJobStatuses.Queued or ConsultGenerationJobStatuses.Scheduled))
        {
            return;
        }

        state.Status = ConsultGenerationJobStatuses.WaitingForUpdate;
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #1503 (D9): <c>Operator/Resume</c> scheduled the job's parked orchestration: it is Queued again, or Scheduled while
    /// its time is still to come. Only a job still waiting changes, so a resume landing after the orchestration's own
    /// <see cref="MarkRunning"/> changes nothing.
    /// </summary>
    public async Task EndWaitingForUpdate()
    {
        var state = EnsureState();
        if (state.Status != ConsultGenerationJobStatuses.WaitingForUpdate)
        {
            return;
        }

        state.Status = state.ScheduledAtUtc is { } scheduledAt && scheduledAt > DateTimeOffset.UtcNow
            ? ConsultGenerationJobStatuses.Scheduled
            : ConsultGenerationJobStatuses.Queued;
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #202: called off before it ran. Its own operation rather than
    /// FinalizeJob, whose body branches on Completed and Failed only — routed
    /// through there a cancelled job would get no History event at all, and
    /// would inherit the "section not reached" bookkeeping that belongs to a
    /// failure. Nothing here ran, so there is nothing to reconcile.
    /// </summary>
    public async Task Cancel()
    {
        var state = EnsureState();
        // #1506 (final review F1): a terminal job at storage 12 is frozen (a 5–30 job is as it was).
        if (Frozen(state))
            return;

        state.Status = ConsultGenerationJobStatuses.Cancelled;
        state.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.History.Add(new JobHistoryEvent(
            "skipped", "Cancelled before the scheduled run.", null, DateTimeOffset.UtcNow));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #368: the retention sweep deletes the produced text — the assembled
    /// documents, the sections, the extracted concepts — and keeps everything
    /// else. Terminal jobs only; idempotent; the hashes were stored at
    /// completion (or are stamped now, for a record from before) so nothing
    /// about what was produced is lost, only the production itself.
    /// </summary>
    public async Task DropText(ConsultGenerationTextDrop input)
    {
        var state = EnsureState();
        if (!IsTerminal(state.Status) || state.TextDroppedAtUtc != null)
        {
            return;
        }

        // #557: the outputs blob goes first — a failure here fails the whole
        // op with nothing persisted, the index still says text present, and
        // the sweep re-signals on its next run; the purge and events legs it
        // already ran are idempotent, and the account's 30-day lifecycle
        // policy is the backstop. The pointer itself stays on the record:
        // TextDroppedAtUtc gates every read of it.
        if (state.OutputsBlob != null)
        {
            await _outputsStore.DeleteAsync(state.OutputsBlob, CancellationToken.None);
        }

        // #547: the held inputs go with the text — same op, same self-healing.
        // #548 split the clocks: an inputs-only drop may already have run, and
        // its stamp says so — nothing left to delete, nothing to re-say.
        if (state.InputsBlob != null && state.InputsDroppedAtUtc == null)
        {
            await _inputsStore.DeleteAsync(state.InputsBlob, CancellationToken.None);
        }

        state.StampOutputHashes();
        state.AssembledDocument = null;
        foreach (var document in state.AssembledDocuments ?? new List<ConsultGenerationResultDocumentState>())
        {
            document.Text = null;
        }

        foreach (var block in state.Blocks.Values)
        {
            block.GeneratedText = null;
        }

        foreach (var node in state.NodeOutputs?.Values ?? Enumerable.Empty<ConsultNodeOutputState>())
        {
            node.Concepts = null;
        }

        state.TextDroppedAtUtc = input.DroppedAtUtc;
        state.History.Add(new JobHistoryEvent("retention", "Produced text deleted (retention policy)", null, input.DroppedAtUtc));
        if (state.InputsBlob != null && state.InputsDroppedAtUtc == null)
        {
            state.InputsDroppedAtUtc = input.DroppedAtUtc;
            state.History.Add(new JobHistoryEvent("retention", "Held inputs deleted (retention policy)", null, input.DroppedAtUtc));
        }
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #548: the inputs clock fired before the outputs clock — the held
    /// inputs alone are deleted. Terminal jobs only; idempotent; a job
    /// holding nothing records nothing. Delete-first as DropText: a failure
    /// persists no stamp, the index still says the inputs are held, and the
    /// sweep re-signals next run. The pointer stays, gated by the stamp; a
    /// later DropText skips what this already dropped.
    /// </summary>
    public async Task DropInputs(ConsultGenerationInputsDrop input)
    {
        var state = EnsureState();
        if (!IsTerminal(state.Status) || state.InputsDroppedAtUtc != null || state.InputsBlob == null)
        {
            return;
        }

        await _inputsStore.DeleteAsync(state.InputsBlob, CancellationToken.None);

        state.InputsDroppedAtUtc = input.DroppedAtUtc;
        state.History.Add(new JobHistoryEvent("retention", "Held inputs deleted (retention policy)", null, input.DroppedAtUtc));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #486: delivery, recorded once on a terminal job. A record that says
    /// nothing is a pre-#486 record; one that says "address-not-set" is a job
    /// the user can see was never emailed.
    /// </summary>
    public async Task RecordDelivery(ConsultGenerationDeliveryRecord input)
    {
        var state = EnsureState();
        if (!IsTerminal(state.Status) || state.DeliveryOutcome != null)
        {
            return;
        }

        state.DeliveryOutcome = input.Outcome;
        state.DeliveryDocumentAttached = input.DocumentAttached;
        state.DeliveredAtUtc = input.Outcome == DeliveryOutcomes.Sent ? input.RecordedAtUtc : null;
        state.History.Add(new JobHistoryEvent(
            "delivery",
            input.Outcome switch
            {
                DeliveryOutcomes.Sent => input.DocumentAttached == true
                    ? "Emailed to the delivery address (document attached)"
                    : "Emailed to the delivery address (link only)",
                DeliveryOutcomes.AddressNotSet => "Not emailed — no delivery address on the account",
                DeliveryOutcomes.NotConfigured => "Not emailed — delivery not configured",
                DeliveryOutcomes.NotRequested => "Not emailed — by your choice",
                _ => "Email failed"
            },
            null,
            input.RecordedAtUtc));
        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>
    /// #1506 (specVersion 31, area 09; final review F1): a job whose record header may no longer change: terminal at record
    /// storage 12 or above. <see cref="ConsultGenerationJobState.ToRecordHeader"/> is the sealed document's header, and a
    /// missing <c>record.json</c> is rebuilt from it, so from the terminal state on no operation writes a header member
    /// (the seal itself is a signal sent after the document is written, so it cannot be the guard). A 5–30 job is never
    /// frozen.
    /// </summary>
    internal static bool Frozen(ConsultGenerationJobState? state) =>
        state is { } job && !string.IsNullOrWhiteSpace(job.JobId)
            && job.SchemaVersion >= V31.RecordSealer.SealedFrom && IsTerminal(job.Status);

    /// <summary>The states nothing may move a job out of.</summary>
    internal static bool IsTerminal(string status) =>
        status is ConsultGenerationJobStatuses.Completed
            or ConsultGenerationJobStatuses.Failed
            or ConsultGenerationJobStatuses.Cancelled;

    /// <summary>
    /// #582: the rule (package-format-v11-design.md § reproducible stages).
    /// A breach of the effective-input hash fails as the by-construction bug
    /// before anything else is looked at. Then, in manifest order (node
    /// level, then fanned items sorted), every stage of a node the package
    /// declared reproducible is counted when its pair exists on both sides
    /// with the same hashVersion and the same inputHash — the only
    /// conditions under which a cross-record outputHash comparison means
    /// anything (hash-definitions § 4) — and the first counted pair whose
    /// outputHash differs fails the rerun naming that stage. Zero counted
    /// pairs is its own named verdict, never a vacuous pass.
    /// </summary>
    internal static (string Verdict, string? Divergence, int Counted) RerunVerdictOf(
        ConsultRerunBaseline baseline,
        IReadOnlyList<ConsultNodeDescriptor>? nodes,
        IReadOnlyDictionary<string, ConsultNodeOutputState>? nodeOutputs,
        string? effectiveInputHash,
        int? effectiveInputHashVersion)
    {
        if (!string.Equals(effectiveInputHash, baseline.EffectiveInputHash, StringComparison.Ordinal)
            || effectiveInputHashVersion != baseline.EffectiveInputHashVersion)
        {
            return (RerunVerdicts.Fail, RerunVerdicts.EffectiveInputsDivergence, 0);
        }

        var counted = 0;

        foreach (var descriptor in nodes ?? Enumerable.Empty<ConsultNodeDescriptor>())
        {
            if (descriptor.Reproducible != true)
            {
                continue;
            }

            foreach (var key in StageKeysOf(descriptor.Id, nodeOutputs))
            {
                var entry = nodeOutputs![key];
                if (!baseline.NodeHashes.TryGetValue(key, out var sourceEntry)
                    || entry.OutputHash == null
                    || sourceEntry.OutputHash == null
                    || entry.HashVersion != sourceEntry.HashVersion
                    || !string.Equals(entry.InputHash, sourceEntry.InputHash, StringComparison.Ordinal))
                {
                    // Shown, not counted: the table names which precondition
                    // failed; the verdict holds only what is comparable.
                    continue;
                }

                counted++;

                if (!string.Equals(entry.OutputHash, sourceEntry.OutputHash, StringComparison.Ordinal))
                {
                    return (RerunVerdicts.Fail, key, counted);
                }
            }
        }

        return counted == 0
            ? (RerunVerdicts.NoReproducibleStages, null, 0)
            : (RerunVerdicts.Pass, null, counted);
    }

    private static IEnumerable<string> StageKeysOf(string nodeId, IReadOnlyDictionary<string, ConsultNodeOutputState>? outputs)
    {
        if (outputs == null)
        {
            yield break;
        }

        if (outputs.ContainsKey(nodeId))
        {
            yield return nodeId;
        }

        foreach (var key in outputs.Keys
            .Where(k => WorkflowItemPath.PathFor(k, nodeId) is not null)
            .OrderBy(k => k, StringComparer.Ordinal))
        {
            yield return key;
        }
    }

    public async Task FinalizeJob(ConsultGenerationJobFinalize input)
    {
        var state = EnsureState();
        // #1506 (final review F1): a terminal job at storage 12 is frozen: a second finalize (the orchestration's catch
        // after its own finalize) changes nothing. A 5–30 job re-finalizes as it always did.
        if (Frozen(state))
            return;

        state.Status = input.Status;
        state.CompletedAtUtc = DateTimeOffset.UtcNow;
        state.FailureStack ??= input.FailureStack;

        foreach (var node in (state.NodeOutputs?.Values ?? Enumerable.Empty<ConsultNodeOutputState>())
            .Where(node => node.Status == ConsultGenerationNodeStatuses.Running))
        {
            node.Status = ConsultGenerationNodeStatuses.Completed;
            node.CompletedAtUtc = DateTimeOffset.UtcNow;

            // The map node completes here rather than through MarkNodeCompleted, so
            // the stage/node count catches up here too (was reported 4/5 on completed
            // jobs otherwise).
            if (input.Status == ConsultGenerationJobStatuses.Completed)
            {
                state.CompletedStageCount = state.TotalStageCount;
            }
        }

        if (input.Status == ConsultGenerationJobStatuses.Completed)
        {
            state.History.Add(new JobHistoryEvent("success", "Done", null, DateTimeOffset.UtcNow));
            state.StampOutputHashes();

            // #582: the rerun's judgment, computed here where both sides'
            // hashes are final, and stamped once — the record's own claim.
            // Only a Completed rerun is judged: a failed replay proves
            // nothing about reproducibility.
            // #1509 (D8): not at 31, whose rerun keeps only the link to its source.
            if (state.RerunBaseline != null && state.RerunVerdict == null && state.SchemaVersion < V31.RecordSealer.SealedFrom)
            {
                var (verdict, divergence, counted) = RerunVerdictOf(
                    state.RerunBaseline, state.Nodes, state.NodeOutputs,
                    state.EffectiveInputHash, state.EffectiveInputHashVersion);
                state.RerunVerdict = verdict;
                state.RerunDivergence = divergence;
                state.History.Add(new JobHistoryEvent(
                    "rerun",
                    verdict switch
                    {
                        RerunVerdicts.Pass => $"Rerun verdict: pass — {counted} reproducible stage(s) matched the source",
                        RerunVerdicts.Fail => "Rerun verdict: fail",
                        _ => "Rerun verdict: no reproducible stages to hold"
                    },
                    divergence,
                    DateTimeOffset.UtcNow));
            }

            // #557: the outputs blob, written after the hashes are stamped so
            // the payload carries them. A write failure is caught HERE — an
            // exception out of FinalizeJob would land in the orchestrator's
            // catch and re-finalize a produced consult as Failed; instead the
            // record stays pre-#557-shaped (text on the entity, no pointer —
            // the invariant: the only copy is never shed without a recorded
            // pointer) and the record itself says what happened.
            try
            {
                state.OutputsBlob = await _outputsStore.WriteAsync(
                    input.AccountKind, state.AppUserId, state.JobId, state.ToOutputsPayload(), CancellationToken.None);
            }
            catch (Exception ex)
            {
                state.History.Add(new JobHistoryEvent(
                    "storage", "Outputs blob not written; the text stays on the record", ex.Message, DateTimeOffset.UtcNow));
            }

            // #557: with the pointer recorded, the entity sheds the four text
            // species — the blob is the copy now. Gated on the pointer: the
            // only copy is never shed after a failed write, and every reader
            // then sees a pre-#557-shaped record.
            if (state.OutputsBlob != null)
            {
                state.AssembledDocument = null;
                foreach (var document in state.AssembledDocuments ?? Enumerable.Empty<ConsultGenerationResultDocumentState>())
                {
                    document.Text = null;
                }

                foreach (var block in state.Blocks.Values)
                {
                    block.GeneratedText = null;
                }

                foreach (var node in state.NodeOutputs?.Values ?? Enumerable.Empty<ConsultNodeOutputState>())
                {
                    node.Concepts = null;
                }
            }
        }
        else if (input.Status == ConsultGenerationJobStatuses.Failed)
        {
            state.FailureError = input.Error;
            state.History.Add(new JobHistoryEvent("failure", "Failed", input.Error, DateTimeOffset.UtcNow));

            foreach (var block in state.Blocks.Values
                .Where(b => b.Status is not (ConsultGenerationBlockStatuses.Completed or ConsultGenerationBlockStatuses.Failed))
                .OrderBy(b => b.Id, StringComparer.Ordinal))
            {
                state.History.Add(new JobHistoryEvent("skipped", $"Section not reached: {block.Name}", null, DateTimeOffset.UtcNow));
            }
        }

        // #551: the job's totals — summed once over the instances that
        // recorded usage (roll-ups and aggregates carry none, so no double
        // count), on Completed and Failed alike: a failed run spent tokens
        // too. Nothing recorded stamps nothing, never zero.
        // #1506 (area 09; R14): a 31 job has no node outputs; its rows' tokens were summed as they were stored.
        state.Tokens ??= state.V31Progress?.Tokens is { } v31Tokens
            ? new ConsultTokenUsage(v31Tokens.Input, v31Tokens.Output)
            : TokensOf(state.NodeOutputs);

        // #552: the derived usage row — the account's day takes this job's
        // numbers exactly once (FinalizeJob can run twice: a reply-leg
        // failure re-finalizes as Failed, and the stamp is the guard the
        // method itself lacks). A storage blip never fails the finalize; the
        // record says what happened, and the numbers stay on the record for
        // an operator to reconcile — the store is derived, never the truth.
        if (state.UsageRecordedAtUtc == null)
        {
            try
            {
                await _usageStore.AddAsync(
                    state.AppUserId,
                    TableAccountUsageStore.DayKey(DateTimeOffset.UtcNow),
                    input.Status == ConsultGenerationJobStatuses.Completed ? 1 : 0,
                    state.Tokens,
                    CancellationToken.None);
                state.UsageRecordedAtUtc = DateTimeOffset.UtcNow;
            }
            catch (Exception ex)
            {
                state.History.Add(new JobHistoryEvent(
                    "storage", "Usage row not written; the record keeps the numbers", ex.Message, DateTimeOffset.UtcNow));
            }
        }

        State = state;

        await _indexStore.UpsertAsync(state.ToIndexEntry(), CancellationToken.None);
    }

    /// <summary>#551: the sum over the instances that recorded usage, or null when none did.</summary>
    internal static ConsultTokenUsage? TokensOf(IReadOnlyDictionary<string, ConsultNodeOutputState>? nodeOutputs)
    {
        var input = 0;
        var output = 0;
        var any = false;

        foreach (var node in nodeOutputs?.Values ?? Enumerable.Empty<ConsultNodeOutputState>())
        {
            if (node.Tokens is { } tokens)
            {
                any = true;
                input += tokens.Input;
                output += tokens.Output;
            }
        }

        return any ? new ConsultTokenUsage(input, output) : null;
    }

    [Function(nameof(ConsultGenerationJobEntity))]
    public static Task RunEntityAsync([EntityTrigger] TaskEntityDispatcher dispatcher)
    {
        return dispatcher.DispatchAsync<ConsultGenerationJobEntity>();
    }

    private ConsultGenerationJobState EnsureState()
    {
        return State ?? ConsultGenerationJobState.Create(string.Empty, string.Empty, Array.Empty<IReadOnlyDictionary<string, string>>());
    }

}

public sealed record ConsultGenerationOrchestrationInput(
    ConsultGenerationRequest Request,
    string AppUserId,
    string? WorkflowPackage = null,
    string? EffectiveInputHash = null,
    IReadOnlyList<ConsultItemStepDescriptor>? ItemSteps = null,
    IReadOnlyList<ConsultNodeDescriptor>? Nodes = null,
    string? ResultNodeId = null,
    IReadOnlyList<IReadOnlyDictionary<string, string>>? Items = null,
    IReadOnlyDictionary<string, string>? DataScalars = null,
    int EffectiveInputHashVersion = 2,
    // v8: declared input id -> type, so the renderer can hand Scriban a real
    // DateOnly or bool instead of a string. Trailing optional, null for jobs
    // already in flight (#215/#217).
    IReadOnlyDictionary<string, string>? InputTypes = null,
    // #315: carried so the completion reply can name them.
    IReadOnlyList<ConsultSkippedDocument>? SkippedDocuments = null,
    string? CatalogRef = null,
    // v6 (package-format-v6-design.md): one item set per fanned collection,
    // keyed by collection id. Non-null selects the v6 path; Items then carries
    // the deliverable's BLOCKS (the result aggregator's expansion) for the
    // entity's section model, while the fan reads these sets.
    IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>>? Collections = null,
    // #158: how the job was submitted ("app" | "email"; null = pre-#158 record)
    // and, for email jobs, where the completion reply goes. Append-only for
    // Durable payload compatibility.
    string? Source = null,
    string? ReplyToAddress = null,
    // v7 (package-format-v7.md): the result set (non-null selects per-
    // deliverable execution) and the effective input map (every declared id
    // present; absent optional inputs as empty strings). Null on every v5/v6
    // job — sleeping instances replay through the legacy arms untouched.
    IReadOnlyList<ConsultResultDescriptor>? Results = null,
    IReadOnlyDictionary<string, string>? Inputs = null,
    // #238: where each input's text came from, as observed by the server at
    // job start. Null on every job recorded before this existed, and on every
    // job whose inputs were typed — absence means "not recorded", never
    // "typed" (docs/DOCUMENT_INPUT.md § 7).
    IReadOnlyDictionary<string, ConsultInputOrigin>? InputOrigins = null,
    // v9 (#428): one origin per document, positionally — origins[id][i]
    // describes element i. The single-origin slot above stays for instances
    // in flight (a scheduled job sleeps up to seven days); new jobs write
    // only this one. Appended last: this is the payload a sleeping instance
    // re-reads.
    IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? InputDocumentOrigins = null,
    // #398: the format registry version the package is read by, and the
    // provenance contract version the record conforms to — package-format@v…
    // and provenance@v…, from the build's attestation. Appended last: this
    // is the payload a sleeping instance re-reads.
    string? PackageFormatRef = null,
    string? ProvenanceRef = null,
    // #403: the terminology edition the server had loaded when the job
    // started, and the server's build. Appended last, same reason.
    TerminologySnapshot? Terminology = null,
    string? TerminologyServerRef = null,
    // v10 (#496): the package has classifiers — the fire set is decided at the
    // boundary, so Items is empty here and the decision activity needs the
    // supplied values (each as its wire JSON, ConsultInputValue.AsJson) to
    // evaluate the conditions. Appended last, same reason.
    bool? Deciding = null,
    IReadOnlyDictionary<string, string>? SuppliedInputs = null,
    // #514: where the job ran and what ran it — the deployment's canonical
    // public host (Public__ApiHost; null when it names none) and the engine
    // build's commit, both from the attestation. Appended last, same reason.
    string? ApiHost = null,
    string? EngineCommit = null,
    // #518: whether the account asked for the completion email at all —
    // false records not-requested and sends nothing; null (a payload from
    // before) means requested. Appended last, same reason.
    bool? EmailRequested = null,
    // v11 #513: the package's macro templates (id → raw markdown) and the
    // account's display name — the expansion facts assembly needs that the
    // orchestrator cannot fetch, snapshotted at start like EmailRequested.
    // Null unless the package declares macros. Appended last, same reason.
    IReadOnlyDictionary<string, string>? MacroTexts = null,
    string? ProfileName = null,
    // v11 #516: the profile's chosen signature block, snapshotted at start —
    // a signature changed mid-run does not change what was promised, and a
    // sleeping scheduled job signs with what was chosen when it was
    // submitted. Null when the package marks nothing signed, and when the
    // account has no chosen block (the engine then records the deliverable
    // as produced unsigned). Appended last, same reason.
    ConsultSignatureSnapshot? Signature = null,
    // #557: the account's kind at start — which text container this job's
    // outputs blob lands in (storage-separation.md § 2.5). Null on payloads
    // from before; the writer's rule falls to personal. Appended last, same
    // reason as everything above.
    string? AccountKind = null,
    // v12 #618 (design § 3): the OPTIONAL macros' resolved values at start
    // (choice, else declared default) — what the deciding boundary filters
    // descriptors with, since DecideActivity never sees the request. Null
    // when the package declares no optional macros. Appended last.
    IReadOnlyDictionary<string, bool>? MacroChoices = null,
    // The engine build's release tag, beside EngineCommit — the release the
    // commit shipped under, as Public/Engine attests. Null when the deployment
    // carried no tag. Appended last, the positional-call rule EngineCommit's
    // neighbours give.
    string? EngineRelease = null,
    // The terminology server's release tag, beside TerminologyServerRef — the
    // release its commit shipped under, as Public/Terminology attests. Null
    // when the server carried no tag. Appended last, same rule.
    string? TerminologyServerRelease = null,
    // v25 (B2 #1001): the formats catalogue ref the package resolved against —
    // its stamp's at 25, else the global pin — carried for B7 to record. Null
    // below 25 on a job started before this field. Appended last, same rule.
    string? FormatsRef = null,
    // v25 (#1038, design § 16): the node ids the gating whens read — the
    // deciding stage's frontier at 25 (where ≤24 ran the classifier closure).
    // Null below 25 and when the job does not decide. Appended last, same rule.
    IReadOnlyList<string>? DecidingNodes = null,
    // v29 (#1303, design § 1.1): the loops over a node's value, each resolved
    // when its source completes. Null below 29 and on a job with none — a 28
    // job in flight binds null and runs as it did. Appended last, same rule.
    IReadOnlyList<string>? UnresolvedLoops = null,
    // v29 (#1304, design § 3.2): the folder items whose if reads a node — folder
    // → item → those nodes; each is decided once they complete (decide-flow-item,
    // GateFolder). Null below 29 and when none. Appended last, same rule.
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>? ItemGates = null,
    // v29 (#1305): the package's specVersion, for the engine's at-29 rules (the
    // deliverable's row at composition, "produced" meaning released). Null on a
    // job started before this field — read as below 29. Appended last, same rule.
    int? PackageSpecVersion = null,
    // #1503 (part 09 § 3.6; D9): started by a build that drains, so the orchestration checks the drain after its
    // schedule wait. False on every payload from before (it reads as absent), and written only when true, so a false
    // input writes the bytes it wrote before. Appended last, same rule.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    bool DrainAware = false);

/// <summary>
/// v11 #516: the chosen signature as it was at job start — the block's id,
/// its text verbatim, and its as-of date (yyyy-MM-dd, when the block was
/// last edited). One nested slot, the TerminologySnapshot precedent.
/// </summary>
public sealed record ConsultSignatureSnapshot(string Id, string Text, string AsOf);

public sealed record ConsultGenerationJobInitialize(
    string JobId,
    string AppUserId,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Items,
    string? WorkflowPackage = null,
    string? EffectiveInputHash = null,
    IReadOnlyList<ConsultItemStepDescriptor>? ItemSteps = null,
    IReadOnlyList<ConsultNodeDescriptor>? Nodes = null,
    int EffectiveInputHashVersion = 2,
    string? CatalogRef = null,
    string? Source = null,
    DateTimeOffset? ScheduledAtUtc = null,
    // #238: see ConsultGenerationOrchestrationInput.InputOrigins.
    IReadOnlyDictionary<string, ConsultInputOrigin>? InputOrigins = null,
    // #315: deliverables the package declared and this job will not produce.
    IReadOnlyList<ConsultSkippedDocument>? SkippedDocuments = null,
    // #361: see ConsultGenerationJobResponse.Collections.
    IReadOnlyList<ConsultCollectionRoster>? Collections = null,
    // #373: the PACKAGE's specVersion — what rules the manifest this job ran
    // was written against. Distinct from SchemaVersion below, which is this
    // record's own storage shape; the two are unrelated ladders that happen to
    // collide at 7.
    //
    // Appended last on purpose: ConsultGenerationEngine calls Initialize
    // POSITIONALLY, so a parameter inserted anywhere else rebinds the arguments
    // after it and compiles while quietly corrupting provenance.
    int? PackageSpecVersion = null,
    // v9 (#428): see ConsultGenerationOrchestrationInput.InputDocumentOrigins.
    // Appended last for the same reason as PackageSpecVersion.
    IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? InputDocumentOrigins = null,
    // #432: the package's title as the pinned manifest carried it — what the
    // reader sees beside the ref, as it was when the job ran. Appended last
    // for the reason PackageSpecVersion gives.
    string? PackageTitle = null,
    // #453: and its tags, as the pinned manifest carried them — authored
    // labels, the safety class of the title; null before v9, an empty list
    // for a v9 package that declared none. Appended last, same reason.
    IReadOnlyList<string>? PackageTags = null,
    // #398: see ConsultGenerationOrchestrationInput. Appended last, same reason.
    string? PackageFormatRef = null,
    string? ProvenanceRef = null,
    // #403: see ConsultGenerationOrchestrationInput. Appended last, same reason.
    TerminologySnapshot? Terminology = null,
    string? TerminologyServerRef = null,
    // v10 (#496): the package has classifiers, so the fire set — and with it
    // the count, the blocks, the pruned nodes — is decided at the boundary,
    // not here. Null on every job before, and on every package without a
    // classifier: those are decided at start. Appended last, same reason.
    bool? Deciding = null,
    // #514: see ConsultGenerationOrchestrationInput. Appended last, same reason.
    string? ApiHost = null,
    string? EngineCommit = null,
    // #547: where the starter held this job's inputs; null when unheld
    // (v5/v6, or the write failed). Appended last — the engine calls
    // Initialize positionally.
    ConsultInputsBlobPointer? InputsBlob = null,
    // #582: the source's hashes when this job is a rerun; null otherwise.
    // Appended last, same positional-call rule.
    ConsultRerunBaseline? RerunBaseline = null,
    // v12 #618 (design § 6): the optional-macro resolutions for the record —
    // value and chosen|default origin per optional macro; null when the
    // package declares none (the control). Appended last, same rule.
    IReadOnlyDictionary<string, ConsultMacroChoice>? MacroChoices = null,
    // v12 #631 (design § 14): the when-excluded macros of a job decided at
    // start; null when nothing was excluded (the control). Appended last,
    // same positional-call rule.
    IReadOnlyList<ConsultExcludedMacro>? ExcludedMacros = null,
    // The engine build's release tag, beside EngineCommit — the release the
    // commit shipped under. Null when the deployment carried no tag. Appended
    // last, the same positional-call rule.
    string? EngineRelease = null,
    // The terminology server's release tag, beside TerminologyServerRef. Null
    // when the server carried no tag. Appended last, same rule.
    string? TerminologyServerRelease = null,
    // #729: for each union input, the arm the supplied value matched. Null when
    // no input is a union. Appended last — the engine calls Initialize positionally.
    IReadOnlyDictionary<string, string>? ResolvedInputTypes = null,
    // #802: the required ids overridden by the submitter's short-input
    // acknowledgement. Null when none. Appended last, same positional rule.
    IReadOnlyList<string>? AcknowledgedShortInputs = null,
    // v25 (B2 #1001): the formats catalogue ref (see ConsultGenerationOrchestrationInput);
    // written into the record since B7 #1006 (provenance@v2026.10.1). Appended last.
    string? FormatsRef = null,
    // v29 (#1303, design § 1.1): the loops whose count is not yet known —
    // written once; ResolveLoop removes each as it settles. Appended last.
    IReadOnlyList<string>? UnresolvedLoops = null,
    // #1503 (specVersion 31, part 09 § 1.2 step 6): a 31 job's header as its start
    // read it — the resolveHash and lockHash it runs and the limits in force
    // (RunLimits.ToJson's ten members) — and when its orchestration started, null
    // at the start (the orchestration's RecordV31Header writes it). All null below
    // 31, so every stored payload reads as before; not written when null, so every
    // 5–30 payload writes the bytes it always wrote. Appended last, same rule.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? ResolveHash = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? LockHash = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    System.Text.Json.Nodes.JsonObject? Limits = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    DateTimeOffset? StartedAtUtc = null,
    // #1505 (specVersion 31, area 08; part 08 § 3; part 06 § 10.3; D15): the signature
    // block a 31 job signs with, by id (never its text), and how it was chosen:
    // "default" (the account's chosen block) or "job" (another, named by the
    // request). Both null when the package does not read profile.signature, and
    // below 31; not written when null. Appended last, same rule.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? SignatureBlockId = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? SignatureChosen = null,
    // #1506 (specVersion 31, area 09; part 08 § 3.1): each supplied input's hash
    // (the canonical hash of its read form's value), by id, for the header's
    // inputs. Null below 31; not written when null. Appended last, same rule.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, string>? InputHashes = null);

/// <summary>
/// v29 (#1303, design § 1.2): a loop over a node's value, settled — the loop,
/// the collection its body fans (its literal <c>node.…</c> text, as a roster's
/// id), its items (id is the 1-based position), the blocks they add (one per
/// item per deliverable sourcing the loop), the job's new total, the moment,
/// and why it has none when the list was empty.
/// </summary>
public sealed record ConsultGenerationLoopResolution(
    string LoopId,
    string Collection,
    IReadOnlyList<ConsultCollectionItem> Items,
    IReadOnlyList<ConsultCollectionItem> Blocks,
    int Total,
    DateTimeOffset ResolvedAtUtc,
    string? Reason = null,
    // v30 (#1341, design § 2.3): a NESTED loop resolves per instance — Path is the
    // outer item's path (its blocks and roster are added; the loop stays unresolved),
    // and one last call with Settled true, once every outer item has its instance,
    // takes the loop off the unresolved list and stamps its row with every instance's
    // items. Trailing; written only when set, so a 29 resolution serializes as before.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Path = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    bool? Settled = null,
    // v30 (#1341, decided 2026-11-10): an instance whose list could not be read — its
    // row records the sentence (no items, no blocks). Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Failure = null);

/// <summary>
/// v30 (#1341, design § 7, record storage 11): one instance of a loop that runs inside a
/// loop — the loop, the outer item's path, how many items it settled to (null when it
/// failed), when, and why it has none (an empty list's reason) or the sentence it failed
/// with. Never an element's value (#369).
/// </summary>
public sealed record ConsultLoopInstanceRow(
    string LoopId,
    string Path,
    int? Count,
    DateTimeOffset ResolvedAtUtc,
    string? Reason = null,
    string? Failure = null,
    // v30 (#1342, decided 2026-11-10): why this instance stopped — a while's passes and its
    // check | until | bound, or a for's until | bound | end — and the sentence. Written only
    // when set, so a #1341 row keeps its bytes.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    int? Passes = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Stopped = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? StopReason = null);

public sealed record ConsultGenerationNodeUpdate(
    string NodeId,
    string Label,
    IReadOnlyList<ClinicalConcept>? Concepts,
    string? InputHash,
    string? OutputHash,
    int CompletedNodeCount,
    int TotalNodeCount,
    // #375: the pair's definition. Appended last for the reason Initialize's
    // trailing fields give: the engine calls this positionally.
    int? HashVersion = null,
    // v10 (#496): a classifier's normalised answer. Appended last, same reason.
    string? Classification = null,
    // #551: what the node's call cost. Appended last, same reason; null on
    // roll-ups and aggregates (no model ran) and on payloads from before.
    ConsultTokenUsage? Tokens = null,
    // v12 #624: a check node's verdict and evidence. Appended last, same
    // positional-call rule.
    ConsultCheckOutcome? Check = null,
    // #639: the activity's own clock — start at entry, execution duration
    // with queue and retry wait excluded. Appended last, same positional
    // rule; null is "not recorded", never zero.
    DateTimeOffset? NodeStartedAtUtc = null,
    long? DurationMs = null,
    // #760 (custom tier): an unattested custom-schema output — the marker, the schema
    // hash, and the content-addressed agent (name@version) that ran. Null on every other
    // node and on payloads from before. Appended last, the positional-call rule.
    bool? Unattested = null,
    string? CustomSchemaHash = null,
    string? CustomAgent = null,
    // v25 (B4 #1003, design § 3.5): the reply's validation against its format.
    // Null on a text format and on payloads from before. Appended last, same rule.
    ConsultValidationOutcome? Validation = null,
    // v25 (B5 #1004, design § 6): the reply's digest, what the completion
    // appended and what it excluded (see NodeRunResult). Null below 25 and on
    // payloads from before. Appended last, same rule.
    string? AgentOutputHash = null,
    IReadOnlyList<ConsultAppendedEntry>? Appended = null,
    IReadOnlyList<ConsultNodeExclusion>? Excluded = null,
    // v30 (#1343, design § 4.2): who produced the value — "computed" on a let's row,
    // null on every other. Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Producer = null);

/// <summary>v10 (#496): what the boundary decided — the one Decide signal.</summary>
public sealed record ConsultGenerationDecision(
    IReadOnlyList<IReadOnlyDictionary<string, string>> Items,
    IReadOnlyList<ConsultNodeDescriptor>? Nodes,
    IReadOnlyList<ConsultResultDescriptor>? Results,
    IReadOnlyList<ConsultSkippedDocument>? SkippedDocuments,
    IReadOnlyList<ConsultCollectionRoster>? Collections,
    IReadOnlyList<ConsultItemStepDescriptor>? ItemSteps,
    IReadOnlyDictionary<string, string>? Classifications,
    DateTimeOffset DecidedAtUtc,
    // v12 #631 (§ 14): the boundary's when-excluded macros. Appended last —
    // the engine calls Decide positionally.
    IReadOnlyList<ConsultExcludedMacro>? ExcludedMacros = null);

public static class ConsultGenerationDecisionFailureKinds
{
    /// <summary>A classifier failed, so the fire set could not be decided.</summary>
    public const string CouldNotDecide = "could-not-decide";
    /// <summary>The classifiers answered and no deliverable's condition held.</summary>
    public const string NothingApplied = "nothing-applied";
}

/// <summary>v10 (#496): a job that ends in the deciding stage.</summary>
public sealed record ConsultGenerationDecisionFailure(
    string Kind,
    string Reason,
    IReadOnlyDictionary<string, string>? Classifications,
    IReadOnlyList<ConsultSkippedDocument>? SkippedDocuments = null,
    // #639: the deciding-stage failure's frames. Appended last.
    string? FailureStack = null);

/// <summary>v26 (#1154): a flow node skipped because it took no branch — the entity's row and the counts.</summary>
public sealed record ConsultGenerationNodeSkip(
    string NodeId,
    string Label,
    string Reason,
    int CompletedNodeCount,
    int TotalNodeCount);

/// <summary>v27 (#1235): an if/case inside a loop skipped one item by condition — the per-item row and its reason (the condition's text).</summary>
public sealed record ConsultGenerationNodeItemSkip(
    string NodeId,
    string ItemId,
    string Label,
    string Reason);

/// <summary>v27 (#1235): the branch an inner if/case took for one item, for its flow row's branches map.</summary>
public sealed record ConsultGenerationFlowBranch(
    string FlowId,
    string ItemId,
    string Branch);

/// <summary>v27 (#1235): a block skipped by condition — the loop's block for the item, with the reason.</summary>
public sealed record ConsultGenerationBlockSkip(
    string BlockId,
    string BlockName,
    string Reason);

public sealed record ConsultGenerationNodeFailure(
    string NodeId,
    string Label,
    string Status,
    string Error,
    IReadOnlyList<ConsultItemStepDescriptor> SkippedNodes,
    // #639: the failure's identity and its frames — Durable's FailureDetails
    // ErrorType and StackTrace (or the exception's own), never its message
    // beyond what Error already carries. Appended last, positional rule.
    string? ErrorType = null,
    string? ErrorStack = null);

/// <summary>
/// #1503 (specVersion 31, area 06; part 08 § 3): a 31 job's header as its orchestration records it: the hashes it runs, the
/// ten limits in force (<c>RunLimits.ToJson</c>'s members), and when the orchestration started. #1506 (area 09; R4; part 08
/// § 8.1): the second call's <paramref name="VersionsRan"/> (lock.json's nested shape minus <c>documentVersion</c>,
/// <c>package</c> and <c>resolve</c>, as this process ran) and <paramref name="RunFacts"/> (the raw value of each run fact the
/// package reads, <c>date</c> as <c>{ value, timeZone }</c>); trailing, optional and not written when null, so a history
/// written before reads as it did and the first call's payload is the bytes it was.
/// </summary>
public sealed record ConsultGenerationV31Header(
    string ResolveHash,
    string LockHash,
    IReadOnlyDictionary<string, int> Limits,
    DateTimeOffset StartedAtUtc,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    System.Text.Json.Nodes.JsonObject? VersionsRan = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    System.Text.Json.Nodes.JsonObject? RunFacts = null);

/// <summary>#1503 (specVersion 31, area 06; D12): a finished row (its key and part 08's state), or a decision (its site's key, no state).</summary>
public sealed record ConsultGenerationV31Progress(string Key, string? State);

/// <summary>
/// #1506 (specVersion 31, area 09; D12): a round of stored rows for <see cref="ConsultGenerationJobEntity.RecordV31Rows"/>: each
/// row's key and state as <see cref="ConsultGenerationV31Progress"/> (a decision's state null, a delivery's
/// <c>delivery:&lt;result&gt;</c>), in the order recorded, and the round's token sums (R14), null when no row had any.
/// </summary>
public sealed record ConsultGenerationV31Rows(IReadOnlyList<ConsultGenerationV31Progress> Rows, ConsultGenerationV31Tokens? Tokens);

/// <summary>#1506 (specVersion 31, area 09; part 08 § 4; R14): token sums, as an agent row's <c>tokens { input, output, total }</c>.</summary>
public sealed record ConsultGenerationV31Tokens(int Input, int Output, int Total);

/// <summary>#1503 (specVersion 31, area 06; D12): a 31 job's progress: rows settled, by state, decisions made, and the last row's key.</summary>
public sealed class ConsultV31ProgressState
{
    public int Rows { get; set; }
    public Dictionary<string, int> States { get; set; } = new(StringComparer.Ordinal);
    public int Decisions { get; set; }
    public string? CurrentKey { get; set; }

    /// <summary>#1506 (area 09; R14): the tokens of the rows stored so far; null, and not written, until a row has some.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ConsultGenerationV31Tokens? Tokens { get; set; }
}

/// <summary>
/// #1506 (specVersion 31, area 09; D13): a 31 job's seal for <see cref="ConsultGenerationJobEntity.RecordV31Seal"/>: the hash of
/// its canonical record document and the document's length in UTF-8 bytes.
/// </summary>
public sealed record ConsultGenerationV31Seal(string RecordHash, long Bytes, int? Rows = null);

public sealed record ConsultGenerationJobFinalize(
    string Status,
    string? Error = null,
    // #557: rides to FinalizeJob so the entity writes the outputs blob into
    // the right container. Appended last — a sleeping completed job replays
    // this payload.
    string? AccountKind = null,
    // #639: the terminal failure's frames — captured where the exception
    // fell; null on completed jobs and failures with no exception. Appended
    // last, positional rule.
    string? FailureStack = null);

/// <summary>#368: the retention sweep's one signal — when the text is deleted.</summary>
public sealed record ConsultGenerationTextDrop(DateTimeOffset DroppedAtUtc);

/// <summary>#548: the shorter inputs clock's signal — the held inputs alone are deleted.</summary>
public sealed record ConsultGenerationInputsDrop(DateTimeOffset DroppedAtUtc);

/// <summary>
/// #582: the source run's hashes, captured by the rerun door at start from
/// the source's own entity state — immutable once Completed — so the verdict
/// at this job's completion compares two records and reads nothing else.
/// Hashes only, never text. Keys are the NodeOutputs keys (nodeId, or
/// nodeId:itemId for fanned items).
/// </summary>
public sealed record ConsultRerunBaseline(
    string SourceJobId,
    string? EffectiveInputHash,
    int? EffectiveInputHashVersion,
    IReadOnlyDictionary<string, ConsultRerunBaselineNode> NodeHashes);

public sealed record ConsultRerunBaselineNode(
    string? InputHash,
    string? OutputHash,
    int? HashVersion);

/// <summary>
/// #582: what a rerun's record says about the replay, judged over the
/// package's own claims (nodes[].reproducible, #550). Never a vacuous pass:
/// a rerun with nothing comparable says so by name.
/// </summary>
public static class RerunVerdicts
{
    public const string Pass = "pass";
    public const string Fail = "fail";
    public const string NoReproducibleStages = "no-reproducible-stages";

    /// <summary>
    /// The RerunDivergence value for the by-construction breach: the two
    /// records' effective-input hashes disagree, which means the replay
    /// itself is wrong — a bug, not a model difference.
    /// </summary>
    public const string EffectiveInputsDivergence = "effective-inputs";
}

/// <summary>
/// #486: what happened to the completion email, written once when the job
/// ends. The address itself is never on the record — it is the account's.
/// </summary>
public static class DeliveryOutcomes
{
    /// <summary>The email went out (with or without the document attached — see DocumentAttached).</summary>
    public const string Sent = "sent";
    /// <summary>The reply activity failed after its retries.</summary>
    public const string Failed = "failed";
    /// <summary>An app job on an account with no verified delivery address.</summary>
    public const string AddressNotSet = "address-not-set";
    /// <summary>The mailbox or app URL is not configured on this deployment.</summary>
    public const string NotConfigured = "not-configured";
    /// <summary>#518: the account chose not to email app-initiated runs; nothing was sent, by design.</summary>
    public const string NotRequested = "not-requested";
}

/// <summary>#486: the orchestrator's one delivery signal.</summary>
public sealed record ConsultGenerationDeliveryRecord(
    string Outcome,
    DateTimeOffset RecordedAtUtc,
    bool? DocumentAttached = null);

/// <summary>
/// #434: everything Initialize would have been given, plus the sentence that
/// says why nothing will run — authored package content (deliverable labels
/// and what each condition wanted), never a supplied value.
/// </summary>
public sealed record ConsultGenerationJobStartFailure(ConsultGenerationJobInitialize Initialize, string Reason);

/// <summary>
/// One completed v7 deliverable: the result aggregator's rendered output with
/// its authored identity. Ordinal is the result-set position — aggregators
/// complete in data-dependent order, so the position travels with the payload.
/// </summary>
public sealed record ConsultGenerationResultDocument(
    string ResultId,
    string Label,
    string Text,
    int Ordinal,
    // v11 #513: what was appended after the aggregated sections, in applied
    // order — inside Text already; this names it. Null when nothing was.
    // Appended last — the engine sends this payload to the entity.
    IReadOnlyList<ConsultAppendedEntry>? Appended = null,
    // v11 #516: signature requested by the package; none chosen on the
    // profile. Only true or null, never false. Appended last, same reason.
    bool? Unsigned = null,
    // v26 (#1155, design § 10): the composed text's hash (the aggregator's
    // agentOutputHash, moved) and the sources composed. Null below 26. Appended last.
    string? ComposedHash = null,
    IReadOnlyList<string>? Sources = null);

/// <summary>
/// One forEach instance's completion: per-item provenance plus the item's chain
/// progress (the fields section-prose-step events are synthesized from).
/// </summary>
public sealed record ConsultGenerationNodeItemUpdate(
    string NodeId,
    string Label,
    string ItemId,
    string ItemName,
    IReadOnlyList<ClinicalConcept>? Concepts,
    string? InputHash,
    string? OutputHash,
    int CompletedChainCount,
    int TotalChainCount,
    // #375: appended last, same reason.
    int? HashVersion = null,
    // #551: what the item's call cost. Appended last, same reason; null is
    // "not recorded", never zero.
    ConsultTokenUsage? Tokens = null,
    // #639: the activity's clock, as on the node update. Appended last.
    DateTimeOffset? NodeStartedAtUtc = null,
    long? DurationMs = null,
    // #760/#980 (custom tier): the unattested marker, the schema hash and the
    // content-addressed agent (name@version), per fan item — the same stamp the
    // node update carries. Null on every other row and on payloads from before.
    // Appended last, the positional-call rule.
    bool? Unattested = null,
    string? CustomSchemaHash = null,
    string? CustomAgent = null,
    // v25 (B4 #1003): the item reply's validation against its format. Appended last.
    ConsultValidationOutcome? Validation = null,
    // v25 (B5 #1004): the item's reply digest, appended entries and exclusions,
    // as on the node update. Appended last.
    string? AgentOutputHash = null,
    IReadOnlyList<ConsultAppendedEntry>? Appended = null,
    IReadOnlyList<ConsultNodeExclusion>? Excluded = null,
    // v30 (#1342, design § 3.3): a while's pass row (draft:2) — recorded and hashed as an
    // item's is, but no item progress (a pass is not an item; the rail's "pass 2 of at
    // most 3" is the Create page's). Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    bool? Pass = null,
    // v30 (#1343, design § 4.2): "computed" on a let's per-item row. Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Producer = null);

/// <summary>
/// v30 (#1342, design § 3.4, record storage 11): a for stopped before its list ran out —
/// its until held, or its max was reached (Stopped "until" | "bound"), or it ran out
/// ("end", nothing not run) — and the items it did not run, each with its blocks.
/// </summary>
public sealed record ConsultGenerationLoopStopped(string LoopId, string Label, string Stopped, string StopReason, IReadOnlyList<ConsultNotRunItem> NotRun,
    // v30 (#1342 B3c, decided 2026-11-10): the instance's outer path for a loop inside a loop —
    // its loop-instance row says why, not the loop's row. Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Path = null);

/// <summary>v30 (#1342): an item a for did not run — its id, name, the reason ("not run: …") and the blocks it would have filled.</summary>
public sealed record ConsultNotRunItem(string ItemId, string ItemName, string Reason, IReadOnlyList<string> BlockIds);

/// <summary>
/// v30 (#1342, design § 3.1, § 3.3, record storage 11): a while stopped — how many passes
/// it ran, why (check | until | bound) and the sentence the record names it by.
/// </summary>
public sealed record ConsultGenerationWhileSettled(string WhileId, string Label, int Passes, string Stopped, string Reason, DateTimeOffset StoppedAtUtc,
    // v30 (#1342 B3c): the outer item's path for a while inside a for — its instance's row,
    // not the while's. Trailing; written only when set.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    string? Path = null);

public sealed class ConsultGenerationJobState
{
    public string JobId { get; set; } = string.Empty;
    public string AppUserId { get; set; } = string.Empty;
    public string Status { get; set; } = ConsultGenerationJobStatuses.Queued;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public int TotalBlockCount { get; set; }
    /// <summary>
    /// The shape of THIS RECORD, not of the package — which fields below a
    /// reader should trust. Stamped by whichever code path produced the record
    /// (CompleteDocument writes 6, CompleteResultDocument 7), never declared by
    /// anyone, and never refused: a record at 2 is read forever.
    ///
    /// PackageSpecVersion is the one an outside reader wants (#373).
    /// </summary>
    public int SchemaVersion { get; set; } = 2;

    /// <summary>
    /// Every value SchemaVersion has ever been stamped with — the published
    /// fact in provenance-versions.json (#400), pinned against this list by
    /// test. A new storage shape is added here and there in the same change.
    /// </summary>
    public static readonly IReadOnlyList<int> StorageVersions = new[] { 2, 6, 7, 8, 9, 10, 11, 12 };

    /// <summary>#373: the specVersion of the package this job ran.</summary>
    public int? PackageSpecVersion { get; set; }

    /// <summary>#432: the package's title at the pinned version; null when untitled, and on every job before it.</summary>
    public string? PackageTitle { get; set; }
    /// <summary>#453: the package's tags at the pinned version; null before v9 and on every job before it.</summary>
    public List<string>? PackageTags { get; set; }
    public string? AnalysisStatus { get; set; }
    public string? AnalysisError { get; set; }
    public int CompletedStageCount { get; set; }
    public int TotalStageCount { get; set; }
    // The deliverable's blocks (#175): v5 = the sections; v6 = the result
    // aggregator's expansion (composite "sourceNodeId:itemId" keys for forEach
    // sources, node ids for scalar sources).
    public Dictionary<string, ConsultGenerationBlockState> Blocks { get; set; } = new();

    // Per-forEach-item chain progress (#175), keyed by the plain item id —
    // the fields section-prose-step events are synthesized from. Disjoint
    // from Blocks by design; the old dual-purpose Sections dict is gone
    // (stored records were wiped prerelease, no legacy shape survives).
    public Dictionary<string, ConsultGenerationItemProgressState> ItemProgress { get; set; } = new();
    public List<JobHistoryEvent> History { get; set; } = new();
    public string? FailureError { get; set; }
    // #434: set when the job was created already Failed because no deliverable
    // applied to its inputs. Nothing ran: FailureError stays null, there are
    // no blocks, and TotalBlockCount is a stated zero. Null on every job that
    // started. v10 (#496): also a job that ended in the deciding stage, with
    // DecisionFailureKind saying which way.
    public string? StartFailure { get; set; }

    // v10 (#496): the boundary. Deciding is stamped at Initialize for a job
    // whose package has classifiers; DecidedAtUtc when the fire set was
    // decided — at start for every other job, at the boundary for one that was
    // deciding. Null DecidedAtUtc with Deciding true = "not yet decided", the
    // named state a reader shows instead of a zero count.
    public bool? Deciding { get; set; }
    public DateTimeOffset? DecidedAtUtc { get; set; }
    // v10 (#496): what the classifiers answered, by node id — declared values,
    // printable; the fire set was decided over them.
    public Dictionary<string, string>? Classifications { get; set; }
    public string? DecisionFailureKind { get; set; }
    public string? WorkflowPackage { get; set; }
    public string? EffectiveInputHash { get; set; }

    // #238: per-input record of where the input text came from. Null for every
    // job whose inputs were typed, and for every job predating this field.
    public Dictionary<string, ConsultInputOrigin>? InputOrigins { get; set; }
    // v9 (#428): the same record per document, positionally. Added beside
    // InputOrigins rather than in its place: records at rest hold the single
    // shape, and a converter on a durable payload is a worse bargain than a
    // second field. A record has one or the other, never both; ToResponse
    // projects either into the one response map.
    public Dictionary<string, List<ConsultInputOrigin>>? InputDocumentOrigins { get; set; }
    // #729: for each union input, the arm the supplied value matched. Null for
    // every job with no union input and every job predating this field.
    public Dictionary<string, string>? ResolvedInputTypes { get; set; }
    // #802: the required ids the submitter acknowledged as short, overriding the
    // content floor. Null for every job that overrode none and every job predating this.
    public List<string>? AcknowledgedShortInputs { get; set; }
    // The effective-input hash definition this job used: null/1 = draft+sections
    // (pre-v5, historical); 2 = draft only (v5/v6); 3 = the declared inputs as
    // strings (v7); 4 = the typed scalars (v8); 5 = structured values with
    // sorted field ids and UTF-8 as-is (v9). Never compared across versions —
    // docs/customizable-workflow/provenance.md.
    public int? EffectiveInputHashVersion { get; set; }

    // LEGACY, read-only since #105: records ≤ 2026-07-17 stored the contract →
    // agent-version map; later records carry catalogRef only (the catalog version
    // document holds the mapping). Kept so old records keep serving their map.
    public Dictionary<string, string>? AgentVersions { get; set; }

    // The concrete output-contract catalog version this job ran under
    // (output-contracts@vYYYY.MM.N) — the registry artifact resolving every
    // agentVersions entry (#93; docs/customizable-workflow/provenance.md).
    public string? CatalogRef { get; set; }

    // #398: the format registry version whose documents define the rules this
    // job's package was interpreted under (package-format@vYYYY.MM.N), and the
    // provenance contract version this record conforms to (provenance@v…) —
    // the build's own, write-once like CatalogRef; null before 2026-08-25.
    public string? PackageFormatRef { get; set; }
    public string? ProvenanceRef { get; set; }

    // v25 (B7 #1006, provenance@v2026.10.1): the formats catalogue version
    // the job ran under (formats@vYYYY.MM.N) — a 25 package's own stamp,
    // else the engine's pin (which a 22–24 custom-schema node runs its
    // generic agent from since #1003). Write-once like CatalogRef; null on
    // records from before.
    public string? FormatsRef { get; set; }

    // v12 #618: the optional-macro resolutions at start; write-once; null
    // when the package declares no optional macros and on records from
    // before.
    public Dictionary<string, ConsultMacroChoice>? MacroChoices { get; set; }

    // v12 #631 (design § 14): macros a when-clause excluded from firing
    // deliverables — recorded by name, the skipped-documents tradition.
    public List<ConsultExcludedMacro>? ExcludedMacros { get; set; }

    // #403: the SNOMED CT edition the terminology server had loaded when the
    // job started (what every concept's flags were answered against) and the
    // server's build (snomed-snowstorm-mcp@<commit>); write-once; null when
    // the server could not be read at start and on records from before.
    public TerminologySnapshot? Terminology { get; set; }
    public string? TerminologyServerRef { get; set; }

    // #514: the canonical public host of the deployment that ran the job —
    // where the data was processed (the residency statement) — and the
    // engine build that ran it. Write-once; null when the deployment names no
    // host, and on records from before.
    public string? ApiHost { get; set; }
    public string? EngineCommit { get; set; }

    // The GitHub Release the engine build was deployed from, beside EngineCommit.
    // Write-once; null when the deployment carried no release tag, and on records
    // from before the field.
    public string? EngineRelease { get; set; }

    // The GitHub Release the terminology server was deployed from, beside
    // TerminologyServerRef. Write-once; null when the server carried no tag, and
    // on records from before the field.
    public string? TerminologyServerRelease { get; set; }
    public List<ConsultItemStepDescriptor>? ItemSteps { get; set; }
    public List<ConsultNodeDescriptor>? Nodes { get; set; }

    // #361: the job's own fan rosters, stamped once beside Nodes. Null on every
    // job recorded before the field existed, which the client falls back from.
    public List<ConsultCollectionRoster>? Collections { get; set; }

    /// <summary>
    /// v29 (#1303, design § 1.1): the loops over a node's value whose count is
    /// not yet known. While any is listed TotalBlockCount is a floor, not the
    /// job's size; ResolveLoop removes each once, when its source completes.
    /// Null below 29 and when the job has none.
    /// </summary>
    public List<string>? UnresolvedLoops { get; set; }

    /// <summary>
    /// v30 (#1341, design § 7, record storage 11): one row per instance of a loop that
    /// runs inside a loop — its loop, outer path, count, settled moment and reason, or
    /// the sentence it failed with. A top-level loop keeps its row on the node. Null
    /// below 30 and when the job has none.
    /// </summary>
    public List<ConsultLoopInstanceRow>? LoopInstances { get; set; }

    /// <summary>
    /// #1503 (specVersion 31, area 06; part 08 § 3): the SHA-256 of the canonical <c>resolve.json</c> and <c>lock.json</c> a
    /// 31 job ran, and the limits in force (exactly <c>RunLimits.ToJson</c>'s ten members), recorded once before any node
    /// runs. Null, and not written, below 31.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? ResolveHash { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? LockHash { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? Limits { get; set; }

    /// <summary>
    /// #1505 (specVersion 31, area 08; part 08 § 3; D15): the header's <c>signatureBlockId</c> (the block a 31 job signed with,
    /// by id, never its text) and <c>signatureChosen</c> (<c>default</c> or <c>job</c>), written once at <c>Initialize</c>. Null,
    /// and not written, when the package reads no signature, below 31, and on a job started before they were recorded.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? SignatureBlockId { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? SignatureChosen { get; set; }

    /// <summary>#1503 (specVersion 31, area 06; D12): a 31 job's progress, counts and the current key only. Null, and not written, below 31.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ConsultV31ProgressState? V31Progress { get; set; }

    /// <summary>
    /// #1506 (specVersion 31, area 09; part 08 § 3; R4): the exact versions that ran, <c>lock.json</c>'s nested shape minus
    /// <c>documentVersion</c>, <c>package</c> and <c>resolve</c>; written once, before any node runs. Null, and not written, below 31.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public System.Text.Json.Nodes.JsonObject? VersionsRan { get; set; }

    /// <summary>
    /// #1506 (part 08 § 8.1): the raw value of each run fact the package reads (<c>date</c> as <c>{ value, timeZone }</c>,
    /// <c>id</c>, <c>package</c>, <c>engine</c>), <c>{}</c> when it reads none; written once, before any node runs. Null, and
    /// not written, below 31.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public System.Text.Json.Nodes.JsonObject? RunFacts { get; set; }

    /// <summary>
    /// #1506 (part 08 § 1.1; D13): the hash of the canonical record document and its length in bytes, written once when the
    /// record is sealed; null until then. Null, and not written, below 31.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? RecordHash { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public long? RecordBytes { get; set; }

    /// <summary>#1508 (area 11): the number of rows the sealed record holds; null until sealed, and for a job sealed before it was written.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public int? RecordRows { get; set; }

    /// <summary>
    /// #1506 (part 08 § 3.1): each supplied input's hash, by id: the canonical hash of its read form's value. Written once at
    /// the start. Null, and not written, below 31.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string>? InputHashes { get; set; }

    public Dictionary<string, ConsultNodeOutputState>? NodeOutputs { get; set; }

    // v6: the result aggregator's rendered output — the deliverable itself
    // (stored text, the same species as sections' GeneratedText).
    public string? AssembledDocument { get; set; }

    // v7: one entry per completed deliverable, ordered by result-set position.
    // Never set on the same record as AssembledDocument.
    public List<ConsultGenerationResultDocumentState>? AssembledDocuments { get; set; }

    // #368: the deliverable hash, stored once at completion rather than
    // derived on every read, so it outlives the text it was computed over.
    // Null on records completed before 2026-08-25, which ToResponse derives.
    public string? WorkflowOutputHash { get; set; }
    public int? WorkflowOutputHashVersion { get; set; }

    // #368: when the produced text was deleted under the retention policy.
    // After it: no AssembledDocument(s) text, no GeneratedText, no Concepts;
    // every hash, node, ref and label stays. Null while the text is present.
    public DateTimeOffset? TextDroppedAtUtc { get; set; }

    // #557: where this job's text lives once written at completion —
    // container + name, never a URL. Kept after the drop (part of the
    // record); TextDroppedAtUtc gates every read of it. Null on pre-#557
    // records and when the completion write failed.
    public ConsultOutputsBlobPointer? OutputsBlob { get; set; }

    // #547: where the starter held this job's inputs, and when the retention
    // drop deleted them. The pointer is kept after the drop;
    // InputsDroppedAtUtc gates every read of it. Null on unheld jobs.
    public ConsultInputsBlobPointer? InputsBlob { get; set; }
    public DateTimeOffset? InputsDroppedAtUtc { get; set; }

    // #582: a rerun's evidence and its judgment. The baseline is the source's
    // hashes, seeded at Initialize; the verdict and the first divergence are
    // stamped once at completion (RerunVerdicts). All null on non-reruns, and
    // on #549-era reruns from before the baseline existed.
    public ConsultRerunBaseline? RerunBaseline { get; set; }
    public string? RerunVerdict { get; set; }
    public string? RerunDivergence { get; set; }

    // #551: the job's token totals, stamped once at completion (Completed or
    // Failed — a failed run spent tokens too) over the node instances that
    // recorded usage. Null when none did, or on records from before: not
    // recorded, never zero. Numbers survive DropText and the blob shed —
    // which is what #552's usage store reads at completion.
    public ConsultTokenUsage? Tokens { get; set; }

    // #552: when the derived usage row took this job's numbers. The guard
    // FinalizeJob itself lacks: the reply leg can re-finalize a job (the
    // orchestrator's catch), and the day row must never count one job twice.
    public DateTimeOffset? UsageRecordedAtUtc { get; set; }

    // #486: what happened to the completion email (DeliveryOutcomes); null
    // on records from before, or while the job is still running.
    public string? DeliveryOutcome { get; set; }
    public DateTimeOffset? DeliveredAtUtc { get; set; }
    public bool? DeliveryDocumentAttached { get; set; }

    // #315: the deliverables this job's inputs excluded. Recorded, so a
    // reader is never left inferring a missing document from a shorter list.
    public List<ConsultSkippedDocument>? SkippedDocuments { get; set; }

    // v12 #624: the deliverables refused by their check — appended as each
    // check settles, never seeded (a mid-run fact, unlike a skip).
    public List<ConsultFailedDocument>? FailedDocuments { get; set; }

    /// <summary>v29 (#1305, design § 4): the deliverables composed and not (yet) released; null below 29 and when none.</summary>
    public List<ConsultHeldDocument>? HeldDocuments { get; set; }

    // #639: the consult's terminal-failure frames; null on completed jobs
    // and failures with no exception.
    public string? FailureStack { get; set; }

    // #158: how the job was submitted ("app" | "email"; null = pre-#158 record).
    public string? Source { get; set; }

    // #157: when a scheduled job was/is due to start (null = immediate job).
    public DateTimeOffset? ScheduledAtUtc { get; set; }

    public static ConsultGenerationJobState Create(
        string jobId,
        string appUserId,
        IReadOnlyList<IReadOnlyDictionary<string, string>> items)
    {
        return new ConsultGenerationJobState
        {
            JobId = jobId,
            AppUserId = appUserId,
            Status = ConsultGenerationJobStatuses.Queued,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            TotalBlockCount = items.Count,
            Blocks = items.ToDictionary(
                item => item["id"],
                item => new ConsultGenerationBlockState
                {
                    Id = item["id"],
                    Name = item.GetValueOrDefault("name", item["id"]),
                    Status = ConsultGenerationBlockStatuses.Pending
                })
        };
    }

    public ConsultGenerationJobIndexEntry ToIndexEntry()
    {
        return new ConsultGenerationJobIndexEntry(
            JobId,
            AppUserId,
            Status,
            CreatedAtUtc,
            StartedAtUtc,
            CompletedAtUtc,
            TotalBlockCount,
            Blocks.Values.Count(b => b.Status is ConsultGenerationBlockStatuses.Completed or ConsultGenerationBlockStatuses.Skipped),
            Blocks.Values.Count(b => b.Status == ConsultGenerationBlockStatuses.Failed),
            Source,
            ScheduledAtUtc,
            FailedAtStart: StartFailure != null,
            TextDroppedAtUtc: TextDroppedAtUtc,
            DeliveryOutcome: DeliveryOutcome,
            DeliveredAtUtc: DeliveredAtUtc,
            Deciding: Deciding == true && DecidedAtUtc == null && StartFailure == null,
            DecisionFailureKind: DecisionFailureKind,
            InputsHeld: InputsBlob != null,
            InputsDroppedAtUtc: InputsDroppedAtUtc,
            // #1506 (final review F5): written only for a job at record storage 12 or later; a 5–30 row has none
            RecordStorage: SchemaVersion >= V31.RecordSealer.SealedFrom ? SchemaVersion : null,
            RecordBytes: RecordBytes,
            RecordRows: RecordRows);
    }

    public ConsultNodeOutputState GetOrAddNodeOutput(string nodeId, string label)
    {
        NodeOutputs ??= new Dictionary<string, ConsultNodeOutputState>(StringComparer.Ordinal);

        if (!NodeOutputs.TryGetValue(nodeId, out var node))
        {
            node = new ConsultNodeOutputState { NodeId = nodeId, Label = label };
            NodeOutputs[nodeId] = node;
        }

        return node;
    }

    public ConsultGenerationBlockState GetOrAddBlock(string blockId, string blockName)
    {
        if (!Blocks.TryGetValue(blockId, out var block))
        {
            block = new ConsultGenerationBlockState
            {
                Id = blockId,
                Name = blockName,
                Status = ConsultGenerationBlockStatuses.Pending
            };

            Blocks[blockId] = block;
        }

        return block;
    }

    public ConsultGenerationItemProgressState GetOrAddItemProgress(string key, string itemId, string itemName)
    {
        if (!ItemProgress.TryGetValue(key, out var progress))
        {
            progress = new ConsultGenerationItemProgressState { Id = itemId, Name = itemName };
            ItemProgress[key] = progress;
        }

        return progress;
    }

    /// <summary>
    /// #428: the one response map, from whichever field this record holds. A
    /// #238-era record's single origin becomes a one-element list — it was one
    /// document, and the reader sees it as such.
    /// </summary>
    private IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? ProjectInputOrigins()
    {
        if (InputDocumentOrigins is { Count: > 0 })
        {
            return InputDocumentOrigins.ToDictionary(
                pair => pair.Key,
                pair => (IReadOnlyList<ConsultInputOrigin>)pair.Value.AsReadOnly(),
                StringComparer.Ordinal);
        }

        return InputOrigins?.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyList<ConsultInputOrigin>)new[] { pair.Value },
            StringComparer.Ordinal);
    }

    /// <summary>
    /// #368: compute the deliverable hashes from the text once and keep them.
    /// Write-once; a no-op when already stamped or when there is no text to
    /// hash. The same three-way dispatch ToResponse derived by until now.
    /// </summary>
    public void StampOutputHashes()
    {
        if (Status != ConsultGenerationJobStatuses.Completed || TextDroppedAtUtc != null)
        {
            return;
        }

        foreach (var document in AssembledDocuments ?? new List<ConsultGenerationResultDocumentState>())
        {
            document.DocumentHash ??= document.Text == null ? null : ConsultGenerationProvenance.Sha256Hex(document.Text);
        }

        if (WorkflowOutputHash != null)
        {
            return;
        }

        if (AssembledDocuments is { Count: > 0 } && AssembledDocuments.All(d => d.Text != null))
        {
            WorkflowOutputHash = ConsultGenerationProvenance.ComputeResultSetHash(
                AssembledDocuments.ToDictionary(d => d.ResultId, d => d.Text!, StringComparer.Ordinal));
            WorkflowOutputHashVersion = ConsultGenerationProvenance.ResultSetHashVersion;
        }
        else if (AssembledDocument != null)
        {
            WorkflowOutputHash = ConsultGenerationProvenance.ComputeAssembledDocumentHash(AssembledDocument);
            WorkflowOutputHashVersion = ConsultGenerationProvenance.AssembledDocumentHashVersion;
        }
        else if (AssembledDocuments is not { Count: > 0 })
        {
            WorkflowOutputHash = ConsultGenerationProvenance.ComputeWorkflowOutputHash(
                Blocks.Values.Where(b => b.Status == ConsultGenerationBlockStatuses.Completed)
                    .ToDictionary(b => b.Id, b => b.GeneratedText ?? string.Empty));
            WorkflowOutputHashVersion = ConsultGenerationProvenance.WorkflowOutputHashVersion;
        }
    }

    /// <summary>
    /// #557: the four text species, exactly — what the outputs blob holds
    /// and the entity sheds. Names and flags (hashes, Appended, Unsigned,
    /// statuses) stay on the entity.
    /// </summary>
    public JobOutputsPayload ToOutputsPayload() => new(
        JobOutputsPayload.CurrentVersion,
        AssembledDocument,
        AssembledDocuments?.Where(d => d.Text != null)
            .Select(d => new JobOutputsDocument(d.ResultId, d.Text!, d.DocumentHash)).ToList(),
        Blocks.Where(b => b.Value.GeneratedText != null)
            .ToDictionary(b => b.Key, b => b.Value.GeneratedText!, StringComparer.Ordinal),
        NodeOutputs?.Where(n => n.Value.Concepts is { Count: > 0 })
            .ToDictionary(n => n.Key, n => (IReadOnlyList<ClinicalConcept>)n.Value.Concepts!, StringComparer.Ordinal));

    /// <summary>
    /// #1506 (specVersion 31, area 09; part 08 §§ 1.1, 3, 3.1; D13): the job header of the canonical record document, in its
    /// JSON names: the package and the builds it ran under, the job's id, state and clocks (round-trip UTC text), the
    /// hashes and versions that ran, the run facts and limits, the signature block by id, the effective-input hash, each
    /// input by id in id order (<c>{ id, origin, hash }</c>, with a document's extraction members), the job's tokens, and
    /// storage 11's terminology snapshot (null at 31).
    /// A member with no value is <c>null</c>, never absent. It holds no input value and no text, and nothing that changes
    /// after the end (<c>recordHash</c>, <c>textDroppedAtUtc</c>, the History event log).
    /// </summary>
    public System.Text.Json.Nodes.JsonObject ToRecordHeader() => new()
    {
        ["schemaVersion"] = SchemaVersion,
        ["packageSpecVersion"] = PackageSpecVersion,
        ["workflowPackage"] = WorkflowPackage,
        ["packageFormatRef"] = PackageFormatRef,
        ["provenanceRef"] = ProvenanceRef,
        ["formatsRef"] = FormatsRef,
        ["catalogRef"] = CatalogRef,
        ["engineCommit"] = EngineCommit,
        ["engineRelease"] = EngineRelease,
        ["apiHost"] = ApiHost,
        // #1506 (final review M3): storage 11's terminology snapshot, still recorded at 12; a 31 job's start reads no
        // terminology server (its packages hold no terminology step), so it is null, never absent.
        ["terminology"] = null,
        ["jobId"] = JobId,
        ["status"] = Status,
        ["error"] = FailureError ?? StartFailure,
        ["createdAtUtc"] = RoundTrip(CreatedAtUtc),
        ["startedAtUtc"] = StartedAtUtc is { } started ? RoundTrip(started) : null,
        ["completedAtUtc"] = CompletedAtUtc is { } completed ? RoundTrip(completed) : null,
        ["resolveHash"] = ResolveHash,
        ["lockHash"] = LockHash,
        ["versionsRan"] = VersionsRan?.DeepClone(),
        ["runFacts"] = RunFacts?.DeepClone(),
        ["limits"] = Limits == null ? null : new System.Text.Json.Nodes.JsonObject(
            Limits.Select(limit => KeyValuePair.Create(limit.Key, (System.Text.Json.Nodes.JsonNode?)limit.Value))),
        ["signatureBlockId"] = SignatureBlockId,
        ["signatureChosen"] = SignatureChosen,
        ["effectiveInputHash"] = EffectiveInputHash,
        ["effectiveInputHashVersion"] = EffectiveInputHashVersion,
        ["inputs"] = RecordInputs(),
        // #1506 (R14; final review M2): the job's token sums over its stored rows (RecordV31Rows), { input, output, total };
        // null when no row had any (no model call). Frozen with the job once it is terminal (Frozen), so the sealed
        // header's sums never change.
        ["tokens"] = V31Progress?.Tokens is { } tokens
            ? new System.Text.Json.Nodes.JsonObject { ["input"] = tokens.Input, ["output"] = tokens.Output, ["total"] = tokens.Total }
            : null,
    };

    /// <summary>A clock as the record writes it: round-trip text, in UTC.</summary>
    private static string RoundTrip(DateTimeOffset at) => at.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// #1506 (part 08 § 3.1; D15): each input, by id in ordinal order: its <c>origin</c> (<c>typed</c>, <c>document</c>,
    /// <c>transcript</c> or <c>previous-run</c>), its <c>hash</c>, and for an input one document filled the document's members
    /// (<c>kind</c>, <c>extractor</c>, <c>pageCount</c>, <c>fileSha256</c>, <c>textSha256</c>, <c>converter</c>, <c>parser</c>,
    /// <c>ocr</c>); for one an earlier run's deliverable filled (#1509, D7), <c>jobId</c> and <c>resultId</c>, the run and the
    /// deliverable it came from, and <c>modelDerived</c>, <c>true</c>; an input of several elements lists them, positionally,
    /// as <c>elements</c>, each its <c>origin</c> and those members.
    /// </summary>
    private System.Text.Json.Nodes.JsonArray RecordInputs()
    {
        var ids = (InputHashes?.Keys ?? Enumerable.Empty<string>())
            .Concat(InputDocumentOrigins?.Keys ?? Enumerable.Empty<string>())
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);
        var inputs = new System.Text.Json.Nodes.JsonArray();
        foreach (var id in ids)
        {
            var origins = InputDocumentOrigins?.GetValueOrDefault(id);
            var input = new System.Text.Json.Nodes.JsonObject
            {
                ["id"] = id,
                ["origin"] = origins is { Count: > 0 } ? OriginOf(origins) : ConsultInputOriginKinds.Typed,
                ["hash"] = InputHashes?.GetValueOrDefault(id),
            };
            if (origins is [var single])
            {
                foreach (var (name, value) in DocumentMembers(single))
                    input[name] = value;
            }
            else if (origins is { Count: > 1 })
            {
                input["elements"] = new System.Text.Json.Nodes.JsonArray(origins.Select(element =>
                {
                    var members = new System.Text.Json.Nodes.JsonObject { ["origin"] = OriginOf([element]) };
                    foreach (var (name, value) in DocumentMembers(element))
                        members[name] = value;
                    return (System.Text.Json.Nodes.JsonNode?)members;
                }).ToArray());
            }

            inputs.Add(input);
        }

        return inputs;
    }

    /// <summary>Part 08 § 3.1's origin of what <paramref name="origins"/> filled an input with: one kind for all, else <c>document</c>.</summary>
    private static string OriginOf(IReadOnlyList<ConsultInputOrigin> origins)
    {
        static string Of(string kind) => kind switch
        {
            ConsultInputOriginKinds.Typed => ConsultInputOriginKinds.Typed,
            ConsultInputOriginKinds.Transcript => ConsultInputOriginKinds.Transcript,
            ConsultInputOriginKinds.PreviousRun => ConsultInputOriginKinds.PreviousRun,
            _ => ConsultInputOriginKinds.Document,
        };

        var kinds = origins.Select(origin => Of(origin.Kind)).Distinct(StringComparer.Ordinal).ToList();
        return kinds.Count == 1 ? kinds[0] : ConsultInputOriginKinds.Document;
    }

    /// <summary>
    /// A document origin's members, as the record names them; none for a typed element; for an element of an earlier run's
    /// deliverable (#1509, D7), the run and deliverable it came from, and that it starts out model-derived.
    /// </summary>
    private static IEnumerable<(string Name, System.Text.Json.Nodes.JsonNode? Value)> DocumentMembers(ConsultInputOrigin origin)
    {
        if (string.Equals(origin.Kind, ConsultInputOriginKinds.Typed, StringComparison.Ordinal))
            yield break;
        if (string.Equals(origin.Kind, ConsultInputOriginKinds.PreviousRun, StringComparison.Ordinal))
        {
            yield return ("jobId", origin.SourceJobId);
            yield return ("resultId", origin.SourceResultId);
            yield return ("modelDerived", true);
            yield break;
        }

        yield return ("kind", origin.Kind);
        // #1506 (final review F4): part 08 § 3.1's extractor, kept for older records' readers
        yield return ("extractor", origin.Extractor);
        yield return ("pageCount", origin.PageCount);
        yield return ("fileSha256", origin.FileSha256);
        yield return ("textSha256", origin.TextSha256);
        yield return ("converter", origin.Converter is { } converter ? new System.Text.Json.Nodes.JsonObject { ["name"] = converter.Name, ["version"] = converter.Version } : null);
        yield return ("parser", origin.Parser is { } parser ? new System.Text.Json.Nodes.JsonObject { ["name"] = parser.Name, ["version"] = parser.Version } : null);
        yield return ("ocr", origin.Ocr is { } ocr ? new System.Text.Json.Nodes.JsonObject { ["service"] = ocr.Service, ["model"] = ocr.Model } : null);
    }

    public ConsultGenerationJobResponse ToResponse()
    {
        // #368: once the text is deleted the sections are gone too — an empty
        // map, not empty strings, so no reader mistakes absence for content.
        var completedSections = Blocks.Values
            .Where(block => block.Status == ConsultGenerationBlockStatuses.Completed && (TextDroppedAtUtc == null || block.GeneratedText != null))
            .ToDictionary(block => block.Id, block => block.GeneratedText ?? string.Empty);

        var failedBlockStacks = Blocks.Values
            .Where(block => block.Status == ConsultGenerationBlockStatuses.Failed && block.ErrorStack != null)
            .ToDictionary(block => block.Id, block => block.ErrorStack!);

        var failedSections = Blocks.Values
            .Where(block => block.Status == ConsultGenerationBlockStatuses.Failed)
            .ToDictionary(block => block.Id, block => block.Error ?? "Section generation failed.");

        // v27 (#1235, design § 1.4): the blocks skipped by condition — done, with
        // no text; the reason is the condition's text.
        var skippedSections = Blocks.Values
            .Where(block => block.Status == ConsultGenerationBlockStatuses.Skipped)
            .ToDictionary(block => block.Id, block => block.Reason ?? "took no branch");

        // #1366: served under the key it is stored by — the item id up to storage 10, the
        // collection and the item at 11 (two loops' items sharing ids never merge).
        var itemProgress = ItemProgress
            .ToDictionary(
                pair => pair.Key,
                pair => new ConsultGenerationItemProgress(
                    pair.Value.Id,
                    pair.Value.Name,
                    pair.Value.Step,
                    pair.Value.CompletedStepCount,
                    pair.Value.TotalStepCount));

        // #1506: record storage 12, the first with a 31 header (the sealer's own floor)
        var v31 = SchemaVersion >= V31.RecordSealer.SealedFrom;

        return new ConsultGenerationJobResponse(
            JobId,
            AppUserId,
            Status,
            // The stored scalar (the phase-7 decision), with the block count as
            // the seed-time fallback.
            TotalBlockCount > 0 ? TotalBlockCount : Blocks.Count,
            completedSections.Count + skippedSections.Count,
            failedSections.Count,
            completedSections,
            failedSections,
            completedSections.Count > 0,
            SchemaVersion,
            AnalysisStatus,
            AnalysisError,
            CompletedStageCount,
            TotalStageCount,
            itemProgress,
            CreatedAtUtc: CreatedAtUtc,
            StartedAtUtc: StartedAtUtc,
            CompletedAtUtc: CompletedAtUtc,
            RuntimeFailureError: FailureError,
            History: History.Count > 0 ? History.AsReadOnly() : null,
            WorkflowPackage: WorkflowPackage,
            EffectiveInputHash: EffectiveInputHash,
            InputOrigins: ProjectInputOrigins(),
            ResolvedInputTypes: ResolvedInputTypes,
            AcknowledgedShortInputs: AcknowledgedShortInputs,
            SkippedDocuments: SkippedDocuments,
            FailedDocuments: FailedDocuments,
            ExcludedMacros: ExcludedMacros,
            FailureStack: FailureStack,
            FailedBlockStacks: failedBlockStacks.Count > 0 ? failedBlockStacks : null,
            Source: Source,
            ScheduledAtUtc: ScheduledAtUtc,
            ItemSteps: ItemSteps,
            // v26 (#1156, record storage 8): the served row — prompt by path, no
            // promptId / forEach / aggregate; the entity keeps the working fields.
            Nodes: PackageSpecVersion >= 26 ? Nodes?.Select(node => node.AsRecordRowAt8()).ToList() : Nodes,
            Collections: Collections,
            NodeOutputs: NodeOutputs?.ToDictionary(
                pair => pair.Key,
                pair => new ConsultGenerationNodeStatusResponse(
                    pair.Value.NodeId,
                    pair.Value.Label,
                    pair.Value.Status,
                    pair.Value.InputHash,
                    pair.Value.OutputHash,
                    pair.Value.CompletedAtUtc,
                    pair.Value.Error,
                    pair.Value.HashVersion,
                    pair.Value.Classification,
                    pair.Value.Tokens,
                    pair.Value.CheckPassed is { } passed
                        ? new ConsultCheckOutcome(passed, pair.Value.CheckUncovered, pair.Value.CheckUntested)
                        : null,
                    pair.Value.StartedAtUtc,
                    pair.Value.DurationMs,
                    pair.Value.ErrorType,
                    pair.Value.ErrorStack,
                    pair.Value.Unattested,
                    pair.Value.CustomSchemaHash,
                    pair.Value.CustomAgent,
                    pair.Value.Validation,
                    pair.Value.AgentOutputHash,
                    pair.Value.Appended,
                    pair.Value.Excluded,
                    pair.Value.Reason,
                    pair.Value.Producer)),
            AgentVersions: AgentVersions,
            EffectiveInputHashVersion: EffectiveInputHashVersion,
            CatalogRef: CatalogRef,
            PackageFormatRef: PackageFormatRef,
            ProvenanceRef: ProvenanceRef,
            FormatsRef: FormatsRef,
            Terminology: Terminology,
            TerminologyServerRef: TerminologyServerRef,
            MacroChoices: MacroChoices,
            ApiHost: ApiHost,
            EngineCommit: EngineCommit,
            EngineRelease: EngineRelease,
            TerminologyServerRelease: TerminologyServerRelease,
            OutputsBlob: OutputsBlob,
            InputsBlob: InputsBlob,
            InputsDroppedAtUtc: InputsDroppedAtUtc,
            // #582: the rerun's lineage and judgment; the baseline itself is
            // working state and stays on the entity.
            RerunOf: RerunBaseline?.SourceJobId,
            RerunVerdict: RerunVerdict,
            RerunDivergence: RerunDivergence,
            // #551: stamped once at completion; null is not recorded, never 0.
            Tokens: Tokens,
            PackageSpecVersion: PackageSpecVersion,
            PackageTitle: PackageTitle,
            StartFailure: StartFailure,
            PackageTags: PackageTags,
            // #368: stored at completion since 2026-08-25 (StampOutputHashes);
            // a record from before derives on read as it always did, by the
            // same three-way dispatch: v7 document set → v3, v6 single
            // document → v2, v5 sections → v1. The deliverable hash of a
            // partial job is undefined, so only completed jobs carry it.
            WorkflowOutputHash: Status != ConsultGenerationJobStatuses.Completed
                ? null
                : WorkflowOutputHash
                    ?? (AssembledDocuments is { Count: > 0 }
                        ? ConsultGenerationProvenance.ComputeResultSetHash(
                            AssembledDocuments.ToDictionary(d => d.ResultId, d => d.Text ?? string.Empty, StringComparer.Ordinal))
                        : AssembledDocument != null
                            ? ConsultGenerationProvenance.ComputeAssembledDocumentHash(AssembledDocument)
                            : ConsultGenerationProvenance.ComputeWorkflowOutputHash(completedSections)),
            WorkflowOutputHashVersion: Status != ConsultGenerationJobStatuses.Completed
                ? null
                : WorkflowOutputHashVersion
                    ?? (AssembledDocuments is { Count: > 0 }
                        ? ConsultGenerationProvenance.ResultSetHashVersion
                        : AssembledDocument != null
                            ? ConsultGenerationProvenance.AssembledDocumentHashVersion
                            : ConsultGenerationProvenance.WorkflowOutputHashVersion),
            AssembledDocument: Status == ConsultGenerationJobStatuses.Completed ? AssembledDocument : null,
            AssembledDocuments: Status == ConsultGenerationJobStatuses.Completed && AssembledDocuments is { Count: > 0 }
                ? AssembledDocuments
                    .Select(d => new ConsultGenerationResultDocumentResponse(
                        d.ResultId,
                        d.Label,
                        d.Text,
                        d.DocumentHash ?? (d.Text == null ? null : ConsultGenerationProvenance.Sha256Hex(d.Text)),
                        d.Appended,
                        d.Unsigned,
                        d.ComposedHash,
                        d.Sources))
                    .ToList()
                : null,
            TextDroppedAtUtc: TextDroppedAtUtc,
            DeliveryOutcome: DeliveryOutcome,
            DeliveredAtUtc: DeliveredAtUtc,
            DeliveryDocumentAttached: DeliveryDocumentAttached,
            Deciding: Deciding,
            DecidedAtUtc: DecidedAtUtc,
            Classifications: Classifications,
            DecisionFailureKind: DecisionFailureKind,
            SkippedBlocks: skippedSections.Count > 0 ? skippedSections : null,
            UnresolvedLoops: UnresolvedLoops is { Count: > 0 } ? UnresolvedLoops : null,
            HeldDocuments: HeldDocuments is { Count: > 0 } ? HeldDocuments : null,
            LoopInstances: LoopInstances is { Count: > 0 } ? LoopInstances : null,
            // #1506 (specVersion 31, area 09; part 08 § 3; part 09 § 6.2): the 31 header and progress, from storage 12 only,
            // so a 5–30 response carries none of them (each is omitted when null).
            ResolveHash: v31 ? ResolveHash : null,
            LockHash: v31 ? LockHash : null,
            VersionsRan: v31 ? (System.Text.Json.Nodes.JsonObject?)VersionsRan?.DeepClone() : null,
            RunFacts: v31 ? (System.Text.Json.Nodes.JsonObject?)RunFacts?.DeepClone() : null,
            Limits: v31 && Limits != null ? new Dictionary<string, int>(Limits, StringComparer.Ordinal) : null,
            SignatureBlockId: v31 ? SignatureBlockId : null,
            SignatureChosen: v31 ? SignatureChosen : null,
            RecordHash: v31 ? RecordHash : null,
            Rows: v31 ? V31Progress?.Rows : null,
            RowStates: v31 && V31Progress != null ? new Dictionary<string, int>(V31Progress.States, StringComparer.Ordinal) : null,
            Decisions: v31 ? V31Progress?.Decisions : null,
            CurrentKey: v31 ? V31Progress?.CurrentKey : null,
            Inputs: v31 ? RecordInputs() : null);
    }
}

/// <summary>One deliverable block: its status and, when finished, its text or error.</summary>
public sealed class ConsultGenerationBlockState
{
    // #639: the section failure's frames, beside its message.
    public string? ErrorStack { get; set; }

    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = ConsultGenerationBlockStatuses.Pending;
    public string? GeneratedText { get; set; }
    public string? Error { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    // v27 (#1235): why the block is Skipped — the condition's text, never a value.
    public string? Reason { get; set; }
}

/// <summary>One completed v7 deliverable: authored identity plus the rendered text.</summary>
public sealed class ConsultGenerationResultDocumentState
{
    public string ResultId { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    // #368: null once the retention policy deleted it; DocumentHash stays.
    public string? Text { get; set; } = string.Empty;
    public int Ordinal { get; set; }
    // #368: stored at completion; null on records from before (derived then).
    public string? DocumentHash { get; set; }
    // v11 #513 (provenance § 7): what was appended after the aggregated
    // sections, in applied order — a macro, then the signature, last.
    // Null on every record without appends, so those store the bytes they
    // always stored.
    public List<ConsultAppendedEntry>? Appended { get; set; }
    // v11 #516: produced unsigned although the package requested a signature.
    // Only true or null — a signed-and-appended document stores nothing here.
    public bool? Unsigned { get; set; }
    // v26 (#1155, design § 10): the composed text's hash and the sources
    // composed — null on every record below 26, so those store the bytes they
    // always stored.
    public string? ComposedHash { get; set; }
    public List<string>? Sources { get; set; }
}

/// <summary>One forEach item's chain progress — the section-prose-step source.</summary>
public sealed class ConsultGenerationItemProgressState
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Step { get; set; }
    public int CompletedStepCount { get; set; }
    public int TotalStepCount { get; set; } = ConsultGenerationItemSteps.TotalStepCount;
}

/// <summary>Per-node run state: status, concepts (for JSON nodes), and provenance hashes.</summary>
public sealed class ConsultNodeOutputState
{
    public string NodeId { get; set; } = string.Empty;

    // Set on per-item entries (composite "nodeId:itemId" keys); null on scalar nodes.
    public string? ItemId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Status { get; set; } = ConsultGenerationNodeStatuses.Running;
    public List<ClinicalConcept>? Concepts { get; set; }
    public string? InputHash { get; set; }
    public string? OutputHash { get; set; }
    // #375: the definition both hashes were computed under; null on records
    // from before the ladder (hash-definitions.md § 4 says what that means).
    public int? HashVersion { get; set; }
    // #551: what this instance's call cost; null on roll-ups, aggregates and
    // records from before — not recorded, never zero.
    public ConsultTokenUsage? Tokens { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? Error { get; set; }
    // v10 (#496): a classifier's answer — a declared value.
    public string? Classification { get; set; }

    // v12 #624: a check node's verdict and evidence; null on every other
    // node and on records from before.
    public bool? CheckPassed { get; set; }
    public List<string>? CheckUncovered { get; set; }
    public List<string>? CheckUntested { get; set; }

    // #639: the activity's clock — start at entry, execution duration with
    // queue and retry wait excluded; null on rows no activity ran for.
    public DateTimeOffset? StartedAtUtc { get; set; }
    public long? DurationMs { get; set; }

    // #639: the failure's identity and frames — the type name and the stack,
    // never the message beyond Error.
    public string? ErrorType { get; set; }
    public string? ErrorStack { get; set; }

    // #760 (custom tier): an unattested custom-schema output. Unattested marks the
    // block as a user-defined shape (no SNOMED, no attested agent); CustomSchemaHash and
    // CustomAgent provenance exactly what shape ran and on which content-addressed agent.
    // Null on every attested node and on records from before.
    public bool? Unattested { get; set; }
    public string? CustomSchemaHash { get; set; }
    public string? CustomAgent { get; set; }

    // v25 (B4 #1003, design § 3.5): the reply's validation against its format
    // — valid with no errors, or every way it missed. Null on a text format
    // and on records from before.
    public ConsultValidationOutcome? Validation { get; set; }

    // v30 (#1343, design § 4.2): "computed" on a let's row; null on every other
    // (and on records from before), and then not written.
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? Producer { get; set; }

    // v25 (B5 #1004, design § 6): the reply's own digest beside OutputHash
    // (definition 6: over the output after this node's reply rendered and its
    // instances composed), what the completion placed, in output order, and
    // what it withheld or removed, by name. Null below 25 and on records from
    // before; the hashes stay when the text is dropped.
    public string? AgentOutputHash { get; set; }
    public List<ConsultAppendedEntry>? Appended { get; set; }
    public List<ConsultNodeExclusion>? Excluded { get; set; }

    // v27 (#1235, record storage 9): why a per-item row is Skipped — an inner
    // if/case took no branch for the item; the condition's text, never a value.
    public string? Reason { get; set; }
}

public static class ConsultGenerationNodeStatuses
{
    public const string Running = "Running";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    public const string Skipped = "Skipped";
}

public static class ConsultGenerationJobStatuses
{
    public const string Queued = "Queued";
    // #157: initialized with a future ScheduledAtUtc; the orchestrator sleeps
    // on a durable timer, then MarkRunning flips it to Running.
    public const string Scheduled = "Scheduled";
    public const string Running = "Running";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    // #202: a Scheduled job called off before its timer fired. Terminal, and
    // distinct from Failed: nothing went wrong and nothing was spent.
    public const string Cancelled = "Cancelled";

    /// <summary>
    /// #1503 (part 09 § 3.6, S09-018; D9): a job held behind a drain — started during one (its orchestration parked), or
    /// a scheduled one whose timer ended during one. Not terminal; it starts after <c>Operator/Resume</c>.
    /// </summary>
    public const string WaitingForUpdate = "Waiting for an update to finish";

    /// <summary>
    /// #1505 (specVersion 31, area 08; part 06 § 8; part 09 § 3.8): a 31 job that succeeded, delivering its released
    /// deliverables; set by <see cref="ConsultGenerationJobEntity.MarkDelivering"/>, from running only. Not terminal; the job
    /// is then Completed, however its delivery went. A 5–30 job never has it.
    /// </summary>
    public const string Delivering = "delivering";
}

public static class ConsultGenerationActivityNames
{
    public const string RunPromptNode = "run-prompt-node";
    // v25 (B4 #1003, design § 3.7): a computed node — no prompt, no model; the
    // operation over its resolved with.
    public const string RunComputedNode = "run-computed-node";
    // v10 (#496): the boundary — decide the fire set over the classifier values.
    public const string DecideDeliverables = "decide-deliverables";
    // v25 (B8 #1027, design § 5.1): a deliverable's prepend/append macros
    // rendered over the job's scope, in an activity like every 25 template.
    public const string RenderDeliverableMacros = "render-deliverable-macros";
    // v27 (#1235, design § 1.3, § 5): an if/case inside a loop decided once per
    // item, in an activity over the item's scope — the orchestrator stays
    // deterministic and reads the branch back on replay.
    public const string DecideFlowItem = "decide-flow-item";

    /// <summary>#1503 (specVersion 31, area 06; D7): one attempt of a 31 agent call. No Durable retry policy: the orchestration retries.</summary>
    public const string RunAgentNodeV31 = "run-agent-node-v31";

    /// <summary>#1503 (specVersion 31, area 06): a 31 rendered node's or deliverable's render.</summary>
    public const string RenderNodeV31 = "render-node-v31";

    /// <summary>
    /// #1505 (specVersion 31, area 08; part 06 § 8; D10, D11): one attempt of one 31 delivery send. No Durable retry policy:
    /// the delivery runner retries inside its window. It never throws for a send's failure.
    /// </summary>
    public const string DeliverV31 = "deliver-v31";

    /// <summary>
    /// #1505 (specVersion 31, area 08; R6): a 31 rule that holds <c>matches</c> or <c>has_word</c>, evaluated so a replay
    /// reads its stored outcome. No Durable retry policy.
    /// </summary>
    public const string EvaluateRuleV31 = "evaluate-rule-v31";

    /// <summary>
    /// #1505 (specVersion 31, area 08; part 09 § 3.9; D14): an alert for the operator, raised by a 31 orchestration so a replay
    /// never raises it twice. No Durable retry policy; it never throws, and its failure never fails the job.
    /// </summary>
    public const string AlertOperatorV31 = "alert-operator-v31";

    /// <summary>#1503 (specVersion 31, area 06): a 31 job's verified <c>resolve.json</c>, for its orchestration's plan.</summary>
    public const string LoadPlanV31 = "load-plan-v31";

    /// <summary>#1503 (specVersion 31, area 06): a 31 job's inputs, profile fields included, read by reference.</summary>
    public const string LoadRunInputsV31 = "load-run-inputs-v31";

    /// <summary>#1503 (part 09 § 3.6; D9): whether the engine is draining, read by a drain-aware orchestration after its schedule wait.</summary>
    public const string CheckDrain = "check-drain";

    /// <summary>
    /// #1506 (specVersion 31, area 09; part 08 § 1.1; D10, D11, D12): a round of a 31 job's record rows: each row's settled
    /// text, then the rows, each written once. A row that differs from the one stored is named in the result, never thrown.
    /// </summary>
    public const string WriteRecordRowsV31 = "write-record-rows-v31";

    /// <summary>
    /// #1506 (specVersion 31, area 09; part 08 § 1.1; D13): a 31 job's record sealed once it is terminal, after
    /// <c>FinalizeJob</c> on every path. Best-effort: its failure is logged and never fails the job. No Durable retry policy.
    /// </summary>
    public const string SealRecordV31 = "seal-record-v31";
}

public static class ConsultGenerationItemSteps
{
    /// <summary>The single SSE event name for every prose step; the payload carries the step id and label.</summary>
    public const string EventName = "item-step";

    /// <summary>Deserialization default for pre-milestone-3 job snapshots without a step list.</summary>
    public const int TotalStepCount = 3;
}

public static class ConsultGenerationBlockStatuses
{
    public const string Pending = "Pending";
    public const string Running = "Running";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    // v27 (#1235, design § 1.4): skipped by condition — an inner if/case took no
    // branch for the item; a named state with its reason, counted as done.
    public const string Skipped = "Skipped";
}

/// <summary>
/// #1366: the key an item's progress is kept by. Up to record storage 10 the item id alone, as
/// those records hold it; from 11 the completing node's collection and the item, so two loops
/// whose items share ids (two lists read off nodes, both numbered from 1) keep apart.
/// </summary>
public static class ConsultItemProgressKeys
{
    public static string Of(int schemaVersion, IReadOnlyList<ConsultNodeDescriptor>? nodes, string nodeId, string itemId) =>
        schemaVersion >= 11 && nodes?.FirstOrDefault(node => node.Id == nodeId) is { } node && CollectionOf(node, nodes) is { Length: > 0 } collection
            ? $"{collection}|{itemId}"
            : itemId;

    /// <summary>
    /// The collection a node fans over — its own forEach on the stored descriptor, else its
    /// nearest loop's (up the in chain), which is what a served record row carries (its
    /// forEach is dropped, AsRecordRowAt8): the entity and the transport key alike.
    /// </summary>
    private static string? CollectionOf(ConsultNodeDescriptor node, IReadOnlyList<ConsultNodeDescriptor> nodes)
    {
        if (node.ForEach is { Length: > 0 } forEach)
        {
            return forEach;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal) { node.Id };
        for (var ownerId = node.In; ownerId is not null && seen.Add(ownerId); )
        {
            if (nodes.FirstOrDefault(n => n.Id == ownerId) is not { } owner)
            {
                return null;
            }

            if (owner.Kind == ConsultNodeFlows.For && owner.Collection is { Length: > 0 } collection)
            {
                return collection;
            }

            ownerId = owner.In;
        }

        return null;
    }
}

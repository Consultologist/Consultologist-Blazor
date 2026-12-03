using System.Text.Json;
using Consultologist.Api.Auth;
using Consultologist.Api.Forms;
using Consultologist.Api.Jobs;
using Azure;
using Consultologist.Api.Models;
using Consultologist.Api.Tests.V31Engine;
using Consultologist.Api.Tests.V31Run;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Consultologist.Api.Tests;

/// <summary>
/// #543: the run half of the forms door, tested directly (no HttpRequestData
/// harness exists — the HTTP shell is the named gap every door has). The
/// origin must be APP-shaped: the account's confirmed address and its #518
/// choice, never the respondent; a misfit refuses the whole start by name
/// and the starter is never called.
/// </summary>
public class FormsRunAtOnceTests
{
    private const string Referral =
        "65M, newly diagnosed adenocarcinoma of the lung, stage IIIA, for consideration of chemoradiation. PMHx HTN.";

    private readonly IAccountSettingsStore _settings = Substitute.For<IAccountSettingsStore>();
    private readonly IConsultGenerationJobStarter _starter = Substitute.For<IConsultGenerationJobStarter>();
    private readonly IWorkflowPackagePinResolver _pinResolver = Substitute.For<IWorkflowPackagePinResolver>();
    private readonly IWorkflowPackageStore _packageStore = Substitute.For<IWorkflowPackageStore>();
    private readonly DurableTaskClient _client = Substitute.For<DurableTaskClient>("test");
    // #1571: the real 31 store over a registry holding no 31 stamp unless a test puts one, so a pin is the 5–30 store's.
    private readonly FakeRegistry _registry = new();

    private FormsIntake CreateDoor()
    {
        _pinResolver.ResolvePinAsync("user-1", Arg.Any<CancellationToken>())
            .Returns(new WorkflowPackageRef("general", "latest"));
        _packageStore.ResolveAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
            .Returns(new WorkflowPackage(V7Fixtures.Minimal() with
            {
                SpecVersion = 8,
                Inputs = new List<WorkflowInputSpec>
                {
                    new("consult_draft", "Consult draft"),
                    new("urgent", "Urgency", Required: false, Type: "enum", Values: new List<string> { "Routine", "Urgent" })
                }
            }));
        _registry.Latest["general"] = "v2026.08.1";

        return new FormsIntake(
            Substitute.For<IAccountAuthorizer>(),
            Substitute.For<IAccountStore>(),
            Substitute.For<IFormResponseBlobStore>(),
            Substitute.For<IFormResponseStore>(),
            _settings,
            _starter,
            _pinResolver,
            _packageStore,
            V31Job.StoreOver(_registry),
            NullLogger<FormsIntake>.Instance);
    }

    private void WithSetting(string key, string? value) =>
        _settings.GetAsync("user-1", key, Arg.Any<CancellationToken>())
            .Returns(value == null ? null : new AccountSetting(key, value, "text/plain", DateTimeOffset.UtcNow));

    [Fact]
    public async Task AStart_IsAppShaped_TheAccountsAddressAndItsChoice_NeverTheRespondent()
    {
        WithSetting(AccountSettingKeys.DeliveryAddress, "doc@clinic.example");
        WithSetting(AccountSettingKeys.EmailPdf, "false");
        _starter.StartAsync(Arg.Any<DurableTaskClient>(), Arg.Any<ConsultGenerationRequest>(), Arg.Any<string>(), Arg.Any<ConsultGenerationJobOrigin>(), Arg.Any<CancellationToken>())
            .Returns(new ConsultGenerationJobStartOutcome("job-1"));

        var result = await CreateDoor().StartRunAsync(
            _client, "user-1", "triage-intake", "17",
            FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral, ["urgent"] = "Urgent" }),
            CancellationToken.None);

        await _starter.Received(1).StartAsync(
            _client,
            Arg.Is<ConsultGenerationRequest>(request =>
                request.WorkflowPackage == null
                && request.Inputs!["consult_draft"].Text == Referral
                && request.Inputs["urgent"].Text == "Urgent"
                && request.InputFormRefs!["consult_draft"] == new ConsultInputFormRef("triage-intake", "17")
                && request.InputFormRefs["urgent"] == new ConsultInputFormRef("triage-intake", "17")),
            "user-1",
            Arg.Is<ConsultGenerationJobOrigin>(origin =>
                origin.Source == ConsultGenerationJobSources.Forms
                && origin.ReplyToAddress == "doc@clinic.example"
                && origin.EmailRequested == false),
            Arg.Any<CancellationToken>());
        Assert.Contains("job-1", System.Text.Json.JsonSerializer.Serialize(result));
    }

    [Fact]
    public async Task NoEmailChoice_MeansRequested_AndNoAddressMeansNull()
    {
        // The default-true trap, inverted into an assertion: an account that
        // chose nothing gets the pre-#518 behaviour, not silence.
        WithSetting(AccountSettingKeys.DeliveryAddress, null);
        WithSetting(AccountSettingKeys.EmailPdf, null);
        _starter.StartAsync(Arg.Any<DurableTaskClient>(), Arg.Any<ConsultGenerationRequest>(), Arg.Any<string>(), Arg.Any<ConsultGenerationJobOrigin>(), Arg.Any<CancellationToken>())
            .Returns(new ConsultGenerationJobStartOutcome("job-1"));

        await CreateDoor().StartRunAsync(
            _client, "user-1", "triage-intake", "17",
            FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral }),
            CancellationToken.None);

        await _starter.Received(1).StartAsync(
            _client, Arg.Any<ConsultGenerationRequest>(), "user-1",
            Arg.Is<ConsultGenerationJobOrigin>(origin =>
                origin.ReplyToAddress == null && origin.EmailRequested == true),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AMisfit_RefusesTheWholeStart_AndTheStarterIsNeverCalled()
    {
        // E2's Other answer: named, and nothing runs — the response stays held.
        var result = await CreateDoor().StartRunAsync(
            _client, "user-1", "triage-intake", "17",
            FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral, ["urgent"] = "As soon as the family arrives" }),
            CancellationToken.None);

        var serialized = System.Text.Json.JsonSerializer.Serialize(result);
        Assert.Contains("urgent", serialized);
        Assert.Contains("is not one of the declared values", serialized);
        await _starter.DidNotReceiveWithAnyArgs().StartAsync(default!, default!, default!, default!, default);
    }

    [Fact]
    public async Task AnUnreadablePin_HoldsWithoutStarting()
    {
        // The door first (its fixture stubs a good package), then the throw —
        // last stub wins in NSubstitute.
        var door = CreateDoor();
        _packageStore.ResolveAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
            .Returns<WorkflowPackage>(_ => throw new InvalidOperationException("registry down"));

        var result = await door.StartRunAsync(
            _client, "user-1", "triage-intake", "17",
            FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral }),
            CancellationToken.None);

        Assert.Contains("held for the picker", System.Text.Json.JsonSerializer.Serialize(result));
        await _starter.DidNotReceiveWithAnyArgs().StartAsync(default!, default!, default!, default!, default);
    }

    [Fact]
    public async Task AStarterRefusal_ReachesTheFlow_ByTheAppDoorsDisclosureRule()
    {
        WithSetting(AccountSettingKeys.DeliveryAddress, null);
        WithSetting(AccountSettingKeys.EmailPdf, null);
        _starter.StartAsync(Arg.Any<DurableTaskClient>(), Arg.Any<ConsultGenerationRequest>(), Arg.Any<string>(), Arg.Any<ConsultGenerationJobOrigin>(), Arg.Any<CancellationToken>())
            .Returns(new ConsultGenerationJobStartOutcome(null, ConsultGenerationJobStartError.RateLimited, "Rate limit reached."));

        var result = await CreateDoor().StartRunAsync(
            _client, "user-1", "triage-intake", "17",
            FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral }),
            CancellationToken.None);

        Assert.Contains("Rate limit reached.", System.Text.Json.JsonSerializer.Serialize(result));
    }

    // ----- the pure request builder -----

    private static List<WorkflowInputSpec> Declarations() => new()
    {
        new("consult_draft", "Consult draft"),
        new("urgent", "Urgency", Required: false, Type: "enum", Values: new List<string> { "Routine", "Urgent" })
    };

    [Fact]
    public void TheBuilder_OmitsBlanks_IgnoresUndeclared_AndRefsEveryIncludedId()
    {
        var (request, refusal) = FormsIntake.BuildRunRequest(
            Declarations(),
            FormResponseJson.Strings(new Dictionary<string, string>
            {
                ["consult_draft"] = Referral,
                ["urgent"] = "",
                ["never_declared"] = "ignored entirely"
            }),
            "triage-intake", "17");

        Assert.Null(refusal);
        Assert.Equal(new[] { "consult_draft" }, request!.Inputs!.Keys);
        Assert.Equal(new[] { "consult_draft" }, request.InputFormRefs!.Keys);
    }

    // ----- v25 (B6 #1005): an object form input filled from its held JSON object -----

    private static List<WorkflowInputSpec> DeclarationsWithIntake()
    {
        var declarations = Declarations();
        declarations.Add(new WorkflowInputSpec("intake", "Intake", Required: false, Type: WorkflowInputTypes.Object,
            Fields: new List<WorkflowFieldSpec>
            {
                new("allergies", "Allergies", Type: WorkflowInputTypes.Array, Items: new WorkflowElementSpec(WorkflowInputTypes.Text)),
                new("on_letrozole", "On letrozole", Type: WorkflowInputTypes.Boolean),
                new("last_visit", "Last visit", Required: false, Type: WorkflowInputTypes.Date),
            }));
        return declarations;
    }

    [Fact]
    public void TheBuilder_FillsAnObjectInput_FromItsHeldJsonObject()
    {
        var (request, refusal) = FormsIntake.BuildRunRequest(
            DeclarationsWithIntake(),
            new Dictionary<string, JsonElement>
            {
                ["consult_draft"] = FormResponseJson.Text(Referral),
                ["intake"] = FormResponseJson.Parse("""{ "on_letrozole": true, "allergies": ["penicillin", "latex"] }"""),
            },
            "triage-intake", "17");

        Assert.Null(refusal);
        Assert.Equal("""{"allergies":["penicillin","latex"],"on_letrozole":true}""", request!.Inputs!["intake"].AsJson());
        Assert.Equal(new ConsultInputFormRef("triage-intake", "17"), request.InputFormRefs!["intake"]);
    }

    [Fact]
    public void AHeldObjectMissingARequiredField_RefusesTheWholeStart_ByName()
    {
        var (request, refusal) = FormsIntake.BuildRunRequest(
            DeclarationsWithIntake(),
            new Dictionary<string, JsonElement>
            {
                ["consult_draft"] = FormResponseJson.Text(Referral),
                ["intake"] = FormResponseJson.Parse("""{ "allergies": ["latex"] }"""),
            },
            "triage-intake", "17");

        Assert.Null(request);
        Assert.Equal("The response's answer for input 'intake' is missing required field 'on_letrozole'.", refusal);
    }

    [Fact]
    public void AnswersForNoDeclaredInput_AreRefusedByName()
    {
        var (request, refusal) = FormsIntake.BuildRunRequest(
            Declarations(),
            FormResponseJson.Strings(new Dictionary<string, string> { ["never_declared"] = "x" }),
            "triage-intake", "17");

        Assert.Null(request);
        Assert.Equal("The response answers none of the package's declared inputs.", refusal);
    }

    // ---- #1571 (D9): run-at-once at a 31 pin holds the response for the picker ----

    /// <summary>The door, its account pinned to <paramref name="pin"/> (after the fixture's own pin: the last stub wins).</summary>
    private FormsIntake DoorPinnedTo(WorkflowPackageRef pin)
    {
        var door = CreateDoor();
        _pinResolver.ResolvePinAsync("user-1", Arg.Any<CancellationToken>()).Returns(pin);
        return door;
    }

    private static IReadOnlyDictionary<string, JsonElement> AReferral() =>
        FormResponseJson.Strings(new Dictionary<string, string> { ["consult_draft"] = Referral });

    public static TheoryData<string> Published31() => new() { "loads", "refused" };

    [Theory]
    [MemberData(nameof(Published31))]
    public async Task APublished31Pin_IsHeldForThePicker_InTrueWords_AndNothingStarts(string kind)
    {
        var pin = kind == "loads"
            ? _registry.Put(RunFixture.Golden("nested-note")).Ref
            : _registry.PutChanged(RunFixture.Golden("nested-note"), resolve: r => r["requires"]!["kinds"]!.AsArray().Add("teleport"));
        var door = DoorPinnedTo(pin);

        var result = await door.StartRunAsync(_client, "user-1", "triage-intake", "17", AReferral(), CancellationToken.None);

        using var answer = JsonDocument.Parse(JsonSerializer.Serialize(result));
        Assert.Equal("error", Assert.Single(answer.RootElement.EnumerateObject()).Name);
        Assert.Equal(
            "A specVersion 31 workflow doesn't run at once from a form response; the response is held for the picker.",
            answer.RootElement.GetProperty("error").GetString());
        await _starter.DidNotReceiveWithAnyArgs().StartAsync(default!, default!, default!, default!, default);
        await _packageStore.DidNotReceive().ResolveAsync(pin, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A30Pin_RunsExactlyAsBefore()
    {
        var package = ByteEquivalence.ByteEquivalenceFixtures.Load("example-two-documents");
        var pin = new WorkflowPackageRef(package.Manifest.Name, package.Manifest.Version);
        var door = DoorPinnedTo(pin);
        _packageStore.ResolveAsync(pin, Arg.Any<CancellationToken>()).Returns(package);
        _starter.StartAsync(Arg.Any<DurableTaskClient>(), Arg.Any<ConsultGenerationRequest>(), Arg.Any<string>(), Arg.Any<ConsultGenerationJobOrigin>(), Arg.Any<CancellationToken>())
            .Returns(new ConsultGenerationJobStartOutcome("job-1"));

        var result = await door.StartRunAsync(_client, "user-1", "triage-intake", "17", AReferral(), CancellationToken.None);

        Assert.Equal("""{"jobId":"job-1"}""", JsonSerializer.Serialize(result));
        await _starter.Received(1).StartAsync(
            _client,
            Arg.Is<ConsultGenerationRequest>(request =>
                request.Inputs!.Count == 1
                && request.Inputs["consult_draft"].Text == Referral
                && request.InputFormRefs!["consult_draft"] == new ConsultInputFormRef("triage-intake", "17")),
            "user-1",
            Arg.Any<ConsultGenerationJobOrigin>(),
            Arg.Any<CancellationToken>());
        Assert.Contains($"{pin.Name}/{pin.Version}/publish.json", _registry.Reads);
    }

    public static TheoryData<string> Unpublished31() => new() { "no stamp", "unreadable registry" };

    [Theory]
    [MemberData(nameof(Unpublished31))]
    public async Task A31PinWithNoStamp_OrAnUnreadableRegistry_GetsTodaysCouldNotBeReadAnswer(string kind)
    {
        WorkflowPackageRef pin;
        if (kind == "no stamp")
        {
            pin = new WorkflowPackageRef("example-nested-note", "v2026.12.1");
        }
        else
        {
            pin = _registry.Put(RunFixture.Golden("nested-note")).Ref;
            _registry.ReadFailure = new RequestFailedException(503, "The server is busy.");
        }

        var door = DoorPinnedTo(pin);
        _packageStore.ResolveAsync(pin, Arg.Any<CancellationToken>())
            .Returns<WorkflowPackage>(_ => throw new WorkflowPackageSpecVersionException(
                pin.ToString(), 31, WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageStore.SupportedSpecVersions));

        var result = await door.StartRunAsync(_client, "user-1", "triage-intake", "17", AReferral(), CancellationToken.None);

        Assert.Equal(
            """{"error":"The pinned package could not be read; the response is held for the picker."}""",
            JsonSerializer.Serialize(result));
        await _starter.DidNotReceiveWithAnyArgs().StartAsync(default!, default!, default!, default!, default);
        await _packageStore.Received(1).ResolveAsync(pin, Arg.Any<CancellationToken>());
    }
}

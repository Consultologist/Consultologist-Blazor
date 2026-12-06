using System.Reflection;
using Consultologist.Api.Jobs;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat.V31;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1503 (Task 13's review; D9): the host's own registrations (<see cref="ApiServices.AddApiServices"/>, which
/// <c>Program.cs</c> calls) give the job starter its 31 branch and its drain, the 31 starter the same drain, and the
/// drain's endpoints and activity what they need. The starter takes the two through optional constructor parameters, so
/// a registration gone missing would not fail the host: 31 packages would silently take the 30 path, and no start would
/// ever park. Nothing here connects to anything: the stores are built over a local connection string, never called.
/// </summary>
public class CompositionTests
{
    [Fact]
    public void TheHostsRegistrations_WireThe31StarterAndTheDrain()
    {
        using var provider = HostServices();
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;

        var drain = services.GetRequiredService<IEngineDrain>();
        Assert.IsType<EngineDrain>(drain);
        Assert.IsType<TextDrainBlobs>(services.GetRequiredService<IDrainBlobs>());

        var starter = Assert.IsType<ConsultGenerationJobStarter>(services.GetRequiredService<IConsultGenerationJobStarter>());
        var v31 = Assert.IsType<V31JobStarter>(FieldOf<V31JobStarter>(starter));
        Assert.Same(services.GetRequiredService<V31JobStarter>(), v31);
        Assert.Same(drain, FieldOf<IEngineDrain>(starter));
        Assert.Same(drain, FieldOf<IEngineDrain>(v31));
        // #1543 (D17): a reference to an earlier 31 run reads that run's record through the host's stores
        Assert.Same(services.GetRequiredService<IRecordRowStore>(), FieldOf<IRecordRowStore>(starter));
        Assert.Same(services.GetRequiredService<IRecordBlobStore>(), FieldOf<IRecordBlobStore>(starter));

        // the drain's endpoints read Operators__AppUserIds (no operator set of their own), and its activity resolves
        var admin = services.GetRequiredService<AdminDrain>();
        Assert.Same(drain, FieldOf<IEngineDrain>(admin));
        Assert.Null(FieldOf<IReadOnlySet<string>>(admin));
        Assert.Same(drain, FieldOf<IEngineDrain>(ActivatorUtilities.CreateInstance<CheckDrainActivity>(services)));
    }

    [Fact]
    public void TheHostsRegistrations_WireThePinRestore_ToTheOperatorsSetting()
    {
        // #1570 (ruling 5, D13): Operator/RestorePin resolves, and reads Operators__AppUserIds as Operator/Drain does
        using var provider = HostServices();
        using var scope = provider.CreateScope();
        var route = scope.ServiceProvider.GetRequiredService<AdminRestorePin>();

        Assert.Same(scope.ServiceProvider.GetRequiredService<RestorePin>(), FieldOf<RestorePin>(route));
        Assert.Null(FieldOf<IReadOnlySet<string>>(route));
    }

    [Fact]
    public void TheHostsRegistrations_GiveThePublisherIts31Branch_AndTheAdmission()
    {
        // #1508 (area 11, Task 16): the publisher takes both through optional constructor parameters; a registration gone
        // missing would answer every 31 publish S09-001 even where the preview setting admits 31
        using var provider = HostServices(preview: "31");
        var publisher = provider.GetRequiredService<WorkflowPackagePublisher>();

        Assert.Same(provider.GetRequiredService<V31PackagePublisher>(), FieldOf<V31PackagePublisher>(publisher));
        Assert.Same(provider.GetRequiredService<SpecVersionAdmission>(), FieldOf<SpecVersionAdmission>(publisher));
        Assert.IsType<V31RegistryWriter>(provider.GetRequiredService<IV31RegistryWriter>());
    }

    [Fact]
    public void TheHostsRegistrations_GiveTheRecordsStores_AsSingletons_WithoutTouchingStorage()
    {
        // #1506 (Task 9): the record's rows (a table) and its text and document (blobs); built over a local connection
        // string and never called, so nothing is created
        using var provider = HostServices();
        using var scope = provider.CreateScope();

        Assert.IsType<TableRecordRowStore>(scope.ServiceProvider.GetRequiredService<IRecordRowStore>());
        Assert.IsType<BlobRecordStore>(scope.ServiceProvider.GetRequiredService<IRecordBlobStore>());
        Assert.Same(provider.GetRequiredService<IRecordRowStore>(), scope.ServiceProvider.GetRequiredService<IRecordRowStore>());
        Assert.Same(provider.GetRequiredService<IRecordBlobStore>(), scope.ServiceProvider.GetRequiredService<IRecordBlobStore>());
    }

    [Fact]
    public void TheHostsRegistrations_GiveTheSealer_ToItsActivityAndTheCancelRoute()
    {
        // #1506 (Task 11): the job routes take the sealers through an optional parameter, so a registration gone missing
        // would silently leave a cancelled 31 job unsealed until a read or the sweep
        using var provider = HostServices();
        using var scope = provider.CreateScope();
        var sealers = scope.ServiceProvider.GetRequiredService<RecordSealers>();

        Assert.Same(sealers, FieldOf<RecordSealers>(ActivatorUtilities.CreateInstance<ConsultGenerationJobs>(scope.ServiceProvider)));
        Assert.Same(sealers, FieldOf<RecordSealers>(ActivatorUtilities.CreateInstance<SealRecordV31Activity>(scope.ServiceProvider)));
    }

    [Fact]
    public void TheHostsStartup_LoadsThe31AgentsCatalogue_SoADefectStopsTheHost()
    {
        // #1504 (D9): what Program.cs resolves before the host runs (ApiServices.ResolveAtStartup) includes the 31 agents
        // catalogue; resolved lazily, a missing or incoherent agents/v31 would instead fail every job start, 5-30 included.
        using (var provider = HostServices(preview: "31"))
        {
            ApiServices.ResolveAtStartup(provider);
            Assert.Contains(("judgement", 1), provider.GetRequiredService<V31AgentsCatalogue>().Agents);
        }

        using var broken = HostServices(services => services.AddSingleton<V31AgentsCatalogue>(
            _ => throw new InvalidOperationException("The 31 agents catalogue file 'agents/v31/agents.json' was not found.")), preview: "31");
        Assert.Contains("agents/v31", Assert.Throws<InvalidOperationException>(() => ApiServices.ResolveAtStartup(broken)).Message);
    }

    [Fact]
    public void WithPreviewUnset_StartupNeverReadsTheV31Catalogue()
    {
        // #1505 ruling 7 (R15): a 5-30 host does not touch agents/v31; a catalogue that throws when touched is never touched
        using var provider = HostServices(services => services.AddSingleton<V31AgentsCatalogue>(
            _ => throw new InvalidOperationException("The 31 agents catalogue was read.")));
        ApiServices.ResolveAtStartup(provider);
    }

    [Fact]
    public void WithPreviewUnset_NoRegistrationAndNoFunctionClass_ReadsTheV31Catalogue()
    {
        // #1505 ruling 7 (R15), the final review: not only the startup resolve. Every registration of the host's container
        // (the job starter, whose 31 branch's store holds the engine's capabilities, among them) and every function class,
        // built as the worker builds one, is built with a catalogue that throws when touched, and none touches it. Only the
        // catalogue's own seams are left out: the catalogue, the capabilities built from it, and their factory.
        var touched = 0;
        var collection = HostCollection(services => services.AddSingleton<V31AgentsCatalogue>(_ =>
        {
            Interlocked.Increment(ref touched);
            throw new InvalidOperationException(CatalogueRead);
        }));
        using var provider = collection.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;
        Type[] seams = [typeof(V31AgentsCatalogue), typeof(EngineCapabilities), typeof(EngineCapabilitiesFactory),
            typeof(Lazy<V31AgentsCatalogue>), typeof(Lazy<EngineCapabilities>)];

        var readers = new List<string>();
        var built = 0;
        void Build(string name, Func<object?> build)
        {
            try
            {
                build();
                built++;
            }
            catch (Exception ex) when (ReadsTheCatalogue(ex))
            {
                readers.Add(name);
            }
            catch (Exception)
            {
                // a registration this test's configuration cannot build (a setting it lacks); it did not read the catalogue
            }
        }

        foreach (var descriptor in collection.Where(d => !d.ServiceType.IsGenericTypeDefinition && !seams.Contains(d.ServiceType)))
            Build(descriptor.ServiceType.FullName!, () => services.GetServices(descriptor.ServiceType).ToList());

        var functionClasses = typeof(ApiServices).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && !t.ContainsGenericParameters
                && t.GetMethods(BindingFlags.Instance | BindingFlags.Public).Any(m => m.GetCustomAttribute<FunctionAttribute>() != null))
            .ToList();
        Assert.Contains(typeof(RunAgentNodeV31Activity), functionClasses);
        foreach (var type in functionClasses)
            Build(type.FullName!, () => ActivatorUtilities.CreateInstance(services, type));

        Assert.Empty(readers);
        Assert.Equal(0, touched);
        Assert.True(built > 100, $"only {built} registrations and function classes were built");
        Assert.IsType<ConsultGenerationJobStarter>(services.GetRequiredService<IConsultGenerationJobStarter>());
    }

    [Fact]
    public void WithPreviewAdmitting31_StartupResolvesIt()
    {
        using var provider = HostServices(preview: "31");
        ApiServices.ResolveAtStartup(provider);
        Assert.Contains(("judgement", 1), provider.GetRequiredService<V31AgentsCatalogue>().Agents);

        using var broken = HostServices(services => services.AddSingleton<V31AgentsCatalogue>(
            _ => throw new InvalidOperationException("The 31 agents catalogue file 'agents/v31/agents.json' was not found.")), preview: "31");
        Assert.Contains("agents/v31", Assert.Throws<InvalidOperationException>(() => ApiServices.ResolveAtStartup(broken)).Message);
    }

    private const string CatalogueRead = "The 31 agents catalogue was read.";

    private static bool ReadsTheCatalogue(Exception? ex)
    {
        for (; ex != null; ex = ex.InnerException)
        {
            if (ex.Message.Contains(CatalogueRead, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    [Fact]
    public void TheRegistry_HasOneLoader()
    {
        // #1508 (2026-11-25, item 11; R20): the Api's singleton, the ingestor (which takes it) and the contract fixture read
        // the same registry through one loader, and TypeRegistry.Read is called from that loader's file alone
        using var provider = HostServices();
        var singleton = provider.GetRequiredService<Consultologist.Api.V31.PublishedTypeRegistry>();
        var ingestor = provider.GetRequiredService<WorkflowPackageIngestor>();
        Assert.Same(singleton, FieldOf<Consultologist.Api.V31.PublishedTypeRegistry>(ingestor));

        var contract = Listing(V31Source.V31Contract.PublishedTypes());
        Assert.Equal(contract, Listing(singleton.Registry));
        Assert.Equal(contract, Listing(FieldOf<Consultologist.Api.V31.PublishedTypeRegistry>(ingestor)!.Registry));

        var root = V31Source.V31Contract.RepoRoot();
        var callers = new[] { "src", "scripts" }
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*.cs", SearchOption.AllDirectories))
            .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
            .Where(file => !file.Contains("/bin/", StringComparison.Ordinal) && !file.Contains("/obj/", StringComparison.Ordinal))
            .Where(file => System.Text.RegularExpressions.Regex.IsMatch(File.ReadAllText(Path.Combine(root, file)), @"(?<![A-Za-z0-9_])TypeRegistry\s*\.\s*Read\s*\("))
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.Equal(["src/Consultologist.PackageFormat/V31/PublishedTypeRegistry.cs"], callers);
    }

    /// <summary>A registry's canonical listing: every format, binding, agent and renderer it holds, as canonical JSON.</summary>
    private static string Listing(TypeRegistry registry)
    {
        static System.Text.Json.Nodes.JsonObject Formats(IReadOnlyDictionary<string, System.Text.Json.Nodes.JsonObject> formats)
        {
            var listed = new System.Text.Json.Nodes.JsonObject();
            foreach (var (name, format) in formats)
                listed[name] = format.DeepClone();
            return listed;
        }

        var renderers = new System.Text.Json.Nodes.JsonObject();
        foreach (var (id, renderer) in registry.BuiltInRenderers)
            renderers[id] = new System.Text.Json.Nodes.JsonObject { ["version"] = renderer.Version, ["header"] = renderer.Header.DeepClone(), ["body"] = renderer.Body };
        return CanonicalJson.Write(new System.Text.Json.Nodes.JsonObject
        {
            ["builtInFormats"] = Formats(registry.BuiltInFormats),
            ["catalogueFormats"] = Formats(registry.CatalogueFormats),
            ["bindings"] = registry.Bindings.DeepClone(),
            ["agents"] = registry.Agents.DeepClone(),
            ["renderers"] = renderers,
        });
    }

    /// <summary>The host's registrations over a configuration a test can give: a local storage connection string; then <paramref name="change"/>.</summary>
    private static ServiceProvider HostServices(Action<IServiceCollection>? change = null, string? preview = null) =>
        HostCollection(change, preview).BuildServiceProvider();

    /// <summary>The collection <see cref="HostServices"/> builds.</summary>
    private static ServiceCollection HostCollection(Action<IServiceCollection>? change = null, string? preview = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AzureWebJobsStorage"] = "UseDevelopmentStorage=true",
                ["Auth:Authority"] = "https://login.example.test/",
                [SpecVersionAdmission.PreviewSetting] = preview,
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddApiServices();
        change?.Invoke(services);
        return services;
    }

    /// <summary>The one instance field of <paramref name="owner"/> typed <typeparamref name="T"/> (a primary constructor's capture included).</summary>
    private static T? FieldOf<T>(object owner) =>
        (T?)owner.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Single(field => field.FieldType == typeof(T)).GetValue(owner);
}

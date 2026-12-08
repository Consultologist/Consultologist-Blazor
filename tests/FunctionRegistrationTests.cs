using System.Reflection;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Consultologist.Api.Tests;

/// <summary>
/// #623's live demo found run-prompt-node registered against a helper with no
/// trigger: a doc comment slid a new method between [Function] and the method
/// it named, the source generator emitted an entry point with zero bindings,
/// and every consult run failed at dispatch — while the suite stayed green,
/// because tests call the method, not the registration. This walks what the
/// generator walks.
/// </summary>
public class FunctionRegistrationTests
{
    private static IEnumerable<MethodInfo> FunctionMethods() =>
        typeof(Api.Jobs.RunPromptNodeActivity).Assembly
            .GetTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => m.GetCustomAttribute<FunctionAttribute>() != null);

    [Fact]
    public void EveryFunction_HasExactlyOneTriggerParameter()
    {
        var offenders = FunctionMethods()
            .Where(m => m.GetParameters().Count(p => p.GetCustomAttributes()
                .Any(a => a.GetType().Name.EndsWith("TriggerAttribute", StringComparison.Ordinal))) != 1)
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void EveryFunctionName_IsRegisteredOnce()
    {
        var duplicates = FunctionMethods()
            .GroupBy(m => m.GetCustomAttribute<FunctionAttribute>()!.Name, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        Assert.Empty(duplicates);
    }

    /// <summary>
    /// v2026.12.1 went live with the drain, the bulk publish and the pin restore on <c>Admin/…</c> routes, and the
    /// Functions host refused all six at startup (<i>"The specified route conflicts with one or more built in
    /// routes"</i>), so each answered 404, on dev and in production. The host reserves a route that begins with
    /// <c>admin</c>, in any case, even under the <c>api</c> prefix; nothing in the build saw it, because tests call the
    /// methods, not the host's router. No route may begin with <c>admin</c> or <c>runtime</c>.
    /// </summary>
    [Fact]
    public void NoHttpRoute_BeginsWithAReservedSegment()
    {
        var offenders = FunctionMethods()
            .SelectMany(m => m.GetParameters()
                .Select(p => p.GetCustomAttribute<HttpTriggerAttribute>())
                .Where(a => a != null)
                .Select(a => (Name: m.GetCustomAttribute<FunctionAttribute>()!.Name, Route: a!.Route ?? m.GetCustomAttribute<FunctionAttribute>()!.Name)))
            .Where(f => f.Route.TrimStart('/').StartsWith("admin", StringComparison.OrdinalIgnoreCase)
                || f.Route.TrimStart('/').StartsWith("runtime", StringComparison.OrdinalIgnoreCase))
            .Select(f => $"{f.Name}: {f.Route}")
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void WorkflowFormats_IsAnAuthenticatedGet_WithPreflight()
    {
        // v25 (B6 #1005): the catalogue read endpoint — one HTTP trigger on
        // its own route, GET for the editor and OPTIONS for the browser's
        // preflight (FunctionCors answers it).
        var method = FunctionMethods().Single(m => m.GetCustomAttribute<FunctionAttribute>()!.Name == "WorkflowFormats");
        var trigger = Assert.Single(method.GetParameters().Select(p => p.GetCustomAttribute<HttpTriggerAttribute>()).Where(a => a != null))!;

        Assert.Equal("WorkflowFormats", trigger.Route);
        Assert.Equal(new[] { "get", "options" }, trigger.Methods);
        Assert.Equal(AuthorizationLevel.Anonymous, trigger.AuthLevel);
    }

    [Fact]
    public void RenderDeliverableMacros_IsTheActivity_NotAHelper()
    {
        // B8 #1027: the deliverable macros' render — a new deployed function
        // name, an activity trigger on the method named RunAsync.
        var method = FunctionMethods().Single(m =>
            m.GetCustomAttribute<FunctionAttribute>()!.Name == Api.Jobs.ConsultGenerationActivityNames.RenderDeliverableMacros);

        Assert.Equal("RunAsync", method.Name);
        Assert.Contains(method.GetParameters(), p => p.GetCustomAttribute<ActivityTriggerAttribute>() != null);
    }

    [Fact]
    public void RunPromptNode_IsTheActivity_NotAHelper()
    {
        var method = FunctionMethods().Single(m =>
            m.GetCustomAttribute<FunctionAttribute>()!.Name == Api.Jobs.ConsultGenerationActivityNames.RunPromptNode);

        Assert.Equal("RunAsync", method.Name);
        Assert.Contains(method.GetParameters(), p => p.GetCustomAttribute<ActivityTriggerAttribute>() != null);
    }

    [Fact]
    public void RunComputedNode_IsTheActivity_NotAHelper()
    {
        var method = FunctionMethods().Single(m =>
            m.GetCustomAttribute<FunctionAttribute>()!.Name == Api.Jobs.ConsultGenerationActivityNames.RunComputedNode);

        Assert.Equal("RunAsync", method.Name);
        Assert.Contains(method.GetParameters(), p => p.GetCustomAttribute<ActivityTriggerAttribute>() != null);
    }

    [Theory]
    [InlineData("GetConsultGenerationJobRows", "ConsultGenerationJobs/{jobId}/Rows")]
    [InlineData("GetConsultGenerationJobRecord", "ConsultGenerationJobs/{jobId}/Record")]
    public void ARecordRoute_IsAGet_WithPreflight_AsTheJobRoutesAre(string name, string route)
    {
        // #1506 (specVersion 31, area 09; D16): a 31 job's rows and record, beside the Links route: the same trigger,
        // GET and OPTIONS (FunctionCors answers the preflight), the account checked in the function.
        var method = FunctionMethods().Single(m => m.GetCustomAttribute<FunctionAttribute>()!.Name == name);
        var trigger = Assert.Single(method.GetParameters().Select(p => p.GetCustomAttribute<HttpTriggerAttribute>()), a => a != null)!;
        var links = FunctionMethods().Single(m => m.GetCustomAttribute<FunctionAttribute>()!.Name == "GetConsultGenerationJobLinks")
            .GetParameters().Select(p => p.GetCustomAttribute<HttpTriggerAttribute>()).Single(a => a != null)!;

        Assert.Equal(route, trigger.Route);
        Assert.Equal(new[] { "get", "options" }, trigger.Methods);
        Assert.Equal(links.AuthLevel, trigger.AuthLevel);
        Assert.Contains(method.GetParameters(), p => p.GetCustomAttributes().Any(a => a.GetType().Name == "DurableClientAttribute"));
    }
}

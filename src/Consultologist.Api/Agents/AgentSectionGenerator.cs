using Consultologist.PackageFormat;
using System.Diagnostics;
using Consultologist.Api.Models;
using Azure.AI.Extensions.OpenAI;
using Azure.AI.Projects;
using Azure.Core;
using Microsoft.Extensions.Logging;
using OpenAI.Responses;
using System.ClientModel;
using System.ClientModel.Primitives;
using Consultologist.PackageFormat.V31.Run;

namespace Consultologist.Api.Agents;

/// <summary>
/// The agent client: sends one rendered prompt to the pinned Foundry agent and returns
/// the assistant text. Prompt content lives in workflow packages (milestone 3 retired
/// the compiled prompt builders); rendering happens at the call sites.
/// </summary>
public sealed class AgentSectionGenerator : IAgentAttempts
{
    private readonly ILogger<AgentSectionGenerator> _logger;
    private readonly TokenCredential _credential;

    /// <summary>#1556 ruling 3 (D7): one send of <paramref name="userMessage"/> to <paramref name="agent"/>: the SDK's response, or what it throws.</summary>
    internal delegate Task<ResponseResult> AgentSend(AgentReference agent, string userMessage, CancellationToken cancellationToken);

    /// <summary>The send tests put in place of the service's (<see cref="Connect"/>'s configuration and client are then not used).</summary>
    private readonly AgentSend? _send;

    /// <summary>#1556 ruling 3 (D7): the generator over <paramref name="send"/>, the tests' seam in place of the Foundry client.</summary>
    internal AgentSectionGenerator(ILogger<AgentSectionGenerator> logger, TokenCredential credential, AgentSend send)
        : this(logger, credential)
    {
        _send = send;
    }

    public AgentSectionGenerator(ILogger<AgentSectionGenerator> logger, TokenCredential credential)
    {
        _logger = logger;
        _credential = credential;

        Console.Error.WriteLine($"[Api.StartupDiagnostics] AgentSectionGenerator constructed. Utc={DateTimeOffset.UtcNow:O}");
        Console.Error.WriteLine(PromptDiagnostics.StartupLine());
        _logger.LogInformation("AgentSectionGenerator constructed. LogPromptText={LogPromptText}", PromptDiagnostics.LogPromptText);
    }

    /// <summary>
    /// Sends one prompt to the given pinned Foundry agent. The caller resolves the pin
    /// through the output-contract catalog: a schema-typed contract's agent is
    /// published with a json_schema text format, so its responses are
    /// schema-conformant JSON — Foundry rejects request-level text options for
    /// agent-bound calls, which is why the format lives on a dedicated agent rather
    /// than on this request.
    /// #551: the response's token usage rides back beside the text — the
    /// Responses API reports one usage object per response, and this is the
    /// only place it exists before it dies with the SDK object.
    /// </summary>
    public async Task<AgentPromptResult> SendPromptAsync(
        string stage,
        string userMessage,
        string agentName,
        string agentVersion,
        CancellationToken cancellationToken)
    {
        var send = Connect(agentName, agentVersion);

        ResponseResult sdkResponse;
        // #245: length and digest, never the prompt — see PromptDiagnostics.
        Console.Error.WriteLine(PromptDiagnostics.Describe("AgentPrompt", stage, userMessage));

        try
        {
            sdkResponse = await SendOnceAsync(send, stage, new AgentReference(agentName, agentVersion), userMessage, cancellationToken);
        }
        catch (ClientResultException ex) when (ex.Status == 400)
        {
            _logger.LogWarning(ex, "Foundry SDK rejected agent version payload. Retrying without agent_reference.version.");

            var retryStopwatch = Stopwatch.StartNew();
            sdkResponse = await send(new AgentReference(agentName), userMessage, cancellationToken);

            _logger.LogInformation(
                "Foundry agent request completed without version. Stage={Stage}, ElapsedMs={ElapsedMs}",
                stage,
                retryStopwatch.ElapsedMilliseconds);
        }

        // the same text handling as TryPromptOnceAsync's (kept apart: 5–30's must not change)
        var assistantText = sdkResponse.GetOutputText();

        if (string.IsNullOrWhiteSpace(assistantText))
        {
            _logger.LogError("Foundry response did not contain assistant text. Stage={Stage}", stage);
            throw new InvalidOperationException("No assistant response found");
        }

        Console.Error.WriteLine(PromptDiagnostics.Describe("AgentResponse", stage, assistantText));
        return new AgentPromptResult(assistantText, UsageOf(sdkResponse.Usage));
    }

    /// <summary>
    /// #1503 (specVersion 31, area 06; part 09 § 3.4; D7), #1556 ruling 3 (D7, D8): one attempt, sent <b>once</b> through the
    /// send <see cref="SendPromptAsync"/> also uses, with no second send without the agent's version (a 400 is not tried
    /// again, and a second send would send the prompt's text again). Its reply; or the service failure it met
    /// (<see cref="AgentAttempt.Of"/>: a 429, a 5xx, a 401 or 403, a 404, another 4xx, a time-out, no connection), which a 31
    /// orchestration waits on and retries itself, or fails the step for; or, #1560 rulings 1 and 2, for a response that is
    /// not a reply (one a <c>content_filters</c> entry blocks, or whose status is not <c>completed</c>), its kind with status
    /// 200 and the response's tokens (<see cref="AgentAttempt.OfResponse"/>, read before any text): its text is never read,
    /// kept or logged. A completed response with no text is a completed attempt with empty text
    /// (<see cref="AgentAttempt.EmptyReply"/>): model output, which the runner's validation, <c>failIfEmpty</c> and
    /// <c>onInvalid</c> decide. #1560 ruling 3 (D8): an answer with a status the table doesn't name propagates as
    /// <see cref="ModelServiceAnswerException"/>, which names only the status and the type. An answer met while the host
    /// cancels (one of those, or the SDK's error on a status word it doesn't know) ends as the cancellation alone, a new
    /// <see cref="OperationCanceledException"/> of <paramref name="cancellationToken"/> with no inner exception. Anything
    /// else (the host's own cancellation, a configuration fault) propagates as it is. A failure is logged by its
    /// kind, its status and its exception's type, never the exception (its message can hold the service's words). One
    /// attempt holds while <c>AzureAI__MaxRetries</c> is 0 (its default): the client's retry policy would otherwise retry a
    /// 429 or a 5xx response inside the attempt.
    /// </summary>
    public async Task<AgentAttempt> TryPromptOnceAsync(
        string stage,
        string userMessage,
        string agentName,
        string agentVersion,
        CancellationToken cancellationToken)
    {
        try
        {
            var send = Connect(agentName, agentVersion);
            Console.Error.WriteLine(PromptDiagnostics.Describe("AgentPrompt", stage, userMessage));
            var response = await SendOnceAsync(send, stage, new AgentReference(agentName, agentVersion), userMessage, cancellationToken);

            if (AgentAttempt.OfResponse(response) is { } ended)
            {
                // by its kind and status only: no diagnostics line, since that one describes a reply's text
                LogFailure(stage, ended, null);
                // the tokens were spent: they ride back as a reply's do, and the runner sums them
                return ended with { Tokens = UsageOf(response.Usage) };
            }

            // the same text handling as SendPromptAsync's (kept apart: 5–30's must not change)
            var assistantText = response.GetOutputText();
            if (string.IsNullOrWhiteSpace(assistantText))
            {
                _logger.LogError("Foundry response did not contain assistant text. Stage={Stage}", stage);
                return AgentAttempt.EmptyReply;
            }

            Console.Error.WriteLine(PromptDiagnostics.Describe("AgentResponse", stage, assistantText));
            return new AgentAttempt(AgentOutcomeKind.Completed, assistantText, UsageOf(response.Usage), null, null);
        }
        catch (Exception ex) when (AgentAttempt.Of(ex, cancellationToken, DateTimeOffset.UtcNow) is { } failed)
        {
            LogFailure(stage, failed, ex.GetType().FullName);
            return failed;
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested && AnswerStatus(ex) is { } answer)
        {
            // #1560 ruling 3 (D8): an answer with a status the table doesn't name; its message could hold patient text, so
            // what propagates names only the status and the type, with no inner exception, and so does the log line
            _logger.LogWarning(
                "Foundry agent attempt ended with an answer the engine does not name. Stage={Stage}, Status={Status}, ExceptionType={ExceptionType}",
                stage,
                answer.Status,
                answer.Type);
            throw new ModelServiceAnswerException(answer.Status, answer.Type);
        }
        catch (Exception ex) when (cancellationToken.IsCancellationRequested
                                   && (AnswerStatus(ex) is not null || AgentAttempt.IsUnknownResponseStatus(ex)))
        {
            // #1560 ruling 3 (D8; Review Focus 4): the service answered while the host cancels; the cancellation wins, and
            // nothing of the answer travels with it (no inner exception: its message could hold patient text), nor does the log line
            _logger.LogWarning(
                "Foundry agent attempt met an answer while the host was cancelling. Stage={Stage}, Status={Status}, ExceptionType={ExceptionType}",
                stage,
                AnswerStatus(ex)?.Status,
                ex.GetType().FullName);
            throw new OperationCanceledException(cancellationToken);
        }
    }

    /// <summary>
    /// #1560 ruling 3 (D8): the HTTP status and the type's full name of <paramref name="failure"/> when it is the model
    /// service's answer (a <see cref="ClientResultException"/>, any status; an <see cref="HttpRequestException"/> with a
    /// status code), else null.
    /// </summary>
    private static (int Status, string Type)? AnswerStatus(Exception failure) => failure switch
    {
        ClientResultException answered => (answered.Status, answered.GetType().FullName!),
        HttpRequestException { StatusCode: { } code } answered => ((int)code, answered.GetType().FullName!),
        _ => null,
    };

    /// <summary>A 31 attempt that ended without a reply: its kind, error kind, status, wait and exception type; never the exception.</summary>
    private void LogFailure(string stage, AgentAttempt failed, string? exceptionType) =>
        _logger.LogWarning(
            "Foundry agent attempt ended without a reply. Stage={Stage}, Kind={Kind}, ErrorKind={ErrorKind}, Status={Status}, RetryAfterMs={RetryAfterMs}, ExceptionType={ExceptionType}",
            stage,
            failed.Kind,
            failed.ErrorKind,
            failed.Status,
            failed.RetryAfterMilliseconds,
            exceptionType);

    /// <summary>
    /// The send to the configured Foundry project (or the tests' <see cref="_send"/>): the configuration's checks and its log
    /// line, then the client, as <see cref="SendPromptAsync"/> has always made them. Throws
    /// <see cref="InvalidOperationException"/> when the configuration is missing.
    /// </summary>
    private AgentSend Connect(string agentName, string agentVersion)
    {
        if (_send != null)
            return _send;

        var endpoint = Environment.GetEnvironmentVariable("AzureAI__Endpoint");
        var azureClientId = Environment.GetEnvironmentVariable("AZURE_CLIENT_ID");
        var isRunningInAzure = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID"));
        var networkTimeoutSeconds = GetEnvironmentInt("AzureAI__NetworkTimeoutSeconds", 270);
        var maxRetries = GetEnvironmentInt("AzureAI__MaxRetries", 0);

        if (isRunningInAzure && string.IsNullOrWhiteSpace(azureClientId))
        {
            _logger.LogError(
                "AZURE_CLIENT_ID is missing while running in Azure. Configure it so DefaultAzureCredential uses the attached user-assigned managed identity.");

            throw new InvalidOperationException(
                "AZURE_CLIENT_ID must be set when running in Azure so DefaultAzureCredential uses the attached user-assigned managed identity.");
        }

        if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(agentName) || string.IsNullOrEmpty(agentVersion))
        {
            _logger.LogError(
                "Azure AI configuration missing. HasEndpoint={HasEndpoint}, HasAgentName={HasAgentName}, HasAgentVersion={HasAgentVersion}",
                !string.IsNullOrEmpty(endpoint),
                !string.IsNullOrEmpty(agentName),
                !string.IsNullOrEmpty(agentVersion));

            throw new InvalidOperationException("Azure AI configuration missing: AzureAI__Endpoint and a catalog-resolved agent name/version are required");
        }

        var endpointUri = new Uri(endpoint);

        _logger.LogInformation(
            "Azure AI configuration loaded. EndpointHost={EndpointHost}, AgentName={AgentName}, AgentVersion={AgentVersion}, HasAzureClientId={HasAzureClientId}",
            endpointUri.Host,
            agentName,
            agentVersion,
            !string.IsNullOrWhiteSpace(azureClientId));

        var projectClientOptions = new AIProjectClientOptions
        {
            NetworkTimeout = TimeSpan.FromSeconds(networkTimeoutSeconds),
            RetryPolicy = new ClientRetryPolicy(maxRetries)
        };

        var projectClient = new AIProjectClient(endpointUri, _credential, projectClientOptions);
        return (agent, message, ct) => CreateAgentResponseAsync(projectClient.ProjectOpenAIClient, agent, message, ct);
    }

    /// <summary>
    /// #1556 ruling 3 (D7): the one send <see cref="SendPromptAsync"/> and <see cref="TryPromptOnceAsync"/> share: logs the
    /// request (its stage, agent and the message's length, never the message), sends it once to <paramref name="agent"/>, and
    /// returns the SDK's response, or throws what the SDK threw.
    /// </summary>
    private async Task<ResponseResult> SendOnceAsync(AgentSend send, string stage, AgentReference agent, string userMessage, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Sending Foundry agent request. Stage={Stage}, AgentName={AgentName}, AgentVersion={AgentVersion}, MessageLength={MessageLength}",
            stage,
            agent.Name,
            agent.Version,
            userMessage.Length);

        var sdkStopwatch = Stopwatch.StartNew();
        var response = await send(agent, userMessage, cancellationToken);

        _logger.LogInformation(
            "Foundry agent request completed with version. Stage={Stage}, ElapsedMs={ElapsedMs}",
            stage,
            sdkStopwatch.ElapsedMilliseconds);
        return response;
    }

    /// <summary>
    /// #551: the provider's counts, or null when the SDK carried none —
    /// never zero. Reasoning tokens are inside OutputTokenCount, per the
    /// Responses contract.
    /// </summary>
    internal static ConsultTokenUsage? UsageOf(ResponseTokenUsage? usage) =>
        usage == null ? null : new ConsultTokenUsage(usage.InputTokenCount, usage.OutputTokenCount);

    /// <summary>#551: one call's text and what it cost — the usage the SDK reported, or null.</summary>
    public sealed record AgentPromptResult(string Text, ConsultTokenUsage? Tokens);

    /// <summary>The Foundry client's send (<see cref="Connect"/>'s); a test reads a response through it over its own transport.</summary>
    internal static async Task<ResponseResult> CreateAgentResponseAsync(
        ProjectOpenAIClient projectOpenAIClient,
        AgentReference agentReference,
        string userMessage,
        CancellationToken cancellationToken)
    {
        var responsesClient = projectOpenAIClient.GetProjectResponsesClientForAgent(agentReference);
        var options = new CreateResponseOptions
        {
            StoredOutputEnabled = false
        };

        options.InputItems.Add(ResponseItem.CreateUserMessageItem(userMessage));

        var response = await responsesClient.CreateResponseAsync(options, cancellationToken);
        return response.Value;
    }

    private static int GetEnvironmentInt(string name, int defaultValue)
    {
        var value = Environment.GetEnvironmentVariable(name);

        if (int.TryParse(value, out var parsed) && parsed >= 0)
        {
            return parsed;
        }

        return defaultValue;
    }
}

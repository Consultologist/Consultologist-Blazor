using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Consultologist.Api.Auth;
using Consultologist.Api.V31;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace Consultologist.Api.Jobs;

/// <summary>
/// #1570 (ruling 5, D13): the operator's restore of one account's pin after the bulk publish, driven by
/// <c>scripts/restore-pins-v31.cs</c>. Gated as <c>Operator/Drain</c> is, and by that alone (401 without an account; 403 unless
/// the account can use the app and is listed in <c>Operators__AppUserIds</c>): a restore writes a 5–30 version, so it does
/// not ask whether the engine admits 31. <c>POST Operator/RestorePin</c> (<see cref="RestorePin.RunAsync"/>; a body it cannot
/// read is a 400 with <c>error</c>) answers <c>{ "owner", "name", "from", "to", "outcome", "pin" }</c>. CORS is applied and
/// each answer is <c>Cache-Control: no-store</c>.
/// </summary>
public sealed class AdminRestorePin(
    IAccountAuthorizer authorizer,
    RestorePin restore,
    ILogger<AdminRestorePin> logger,
    // Tests name the operators; the engine reads Operators__AppUserIds, as Operator/Drain does.
    IReadOnlySet<string>? operators = null)
{
    [Function("AdminRestorePin")]
    public async Task<HttpResponseData> RestoreAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "Operator/RestorePin")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;
        if (await AdminDrain.OperatorRefusalAsync(authorizer, operators, req, cancellationToken) is { } refused)
        {
            return refused;
        }

        var (request, error) = RestorePinRequest.Read(await req.ReadAsStringAsync() ?? "");
        if (request is null)
        {
            logger.LogWarning("Operator/RestorePin: the body does not read.");
            return await RespondAsync(req, HttpStatusCode.BadRequest, new JsonObject { ["error"] = error }, cancellationToken);
        }

        return await RespondAsync(req, HttpStatusCode.OK, await restore.RunAsync(request, cancellationToken), cancellationToken);
    }

    private static async Task<HttpResponseData> RespondAsync(HttpRequestData req, HttpStatusCode status, JsonObject body, CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(status);
        FunctionCors.Apply(req, response);
        response.Headers.Add("Cache-Control", "no-store");
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        await response.Body.WriteAsync(new UTF8Encoding(false).GetBytes(body.ToJsonString()), cancellationToken);
        return response;
    }
}

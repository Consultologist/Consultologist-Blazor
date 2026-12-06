using System.Text.Json.Nodes;

namespace Consultologist.PackageFormat.V31.Run;

/// <summary>
/// #1504 ruling 3 (area 07, R3): a 31 <c>concept_list</c>'s concepts each carry a required <c>source</c>, which the engine
/// stamps after the reply, as 30's did (<c>ConceptOutputContract</c>): the node's well-known source
/// (<see cref="WorkflowNodeDefaults.WellKnownConceptSources"/>), else its id. The agent that answers a <c>concept_list</c>
/// (<c>concept-extraction</c>) replies under its own strict schema, which has no <c>source</c>, so a reply is stamped
/// before it is held to the format; a concept that already has one keeps it. The live runner and the byte-equivalence
/// harness both stamp here.
/// </summary>
public static class ConceptSources
{
    /// <summary>Whether <paramref name="format"/>, an agent entry's format site in <paramref name="plan"/>, is the registry's <c>concept_list</c>.</summary>
    public static bool IsConceptList(RunPlan plan, JsonNode? format) =>
        format is JsonObject { Count: 1 } site
        && SourceLayout.Text(site["$ref"]) is { } reference
        && plan.Document["formats"]?["$defs"] is JsonObject bundle
        && reference.StartsWith("#/$defs/", StringComparison.Ordinal)
        && bundle[reference["#/$defs/".Length..]] is JsonObject definition
        && SourceLayout.Text(definition["$id"]) is { } id
        && id.StartsWith("urn:consultologist:format:concept_list@", StringComparison.Ordinal);

    /// <summary>
    /// <paramref name="value"/> with each concept that has no <c>source</c> given <paramref name="nodeId"/>'s stamp; any
    /// other value as it is.
    /// </summary>
    public static JsonNode? Stamp(JsonNode? value, string nodeId)
    {
        if (value is not JsonObject { } reply || reply["concepts"] is not JsonArray concepts)
            return value;
        var source = WorkflowNodeDefaults.WellKnownConceptSources.GetValueOrDefault(nodeId, nodeId);
        foreach (var concept in concepts.OfType<JsonObject>())
        {
            if (!concept.ContainsKey("source"))
                concept["source"] = source;
        }

        return reply;
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record PoliciesRequest
{
    /// <summary>
    /// Determines whether the permissions specified in the policy are to be allowed (Allow) or denied (Deny). If you set the value of the effect parameter to Deny for the AddPolicyStatement operation, you must also set the value of the effect parameter in the policy to Deny for the PutPolicy operation.
    /// </summary>
    [JsonPropertyName("effect")]
    public required Effect Effect
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The action that the principal can use on the resource. For example, entityresolution:GetIdMappingJob, entityresolution:GetMatchingJob.
    /// </summary>
    [JsonPropertyName("action")]
    public required IReadOnlyList<string> Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services service or Amazon Web Services account that can access the resource defined as ARN.
    /// </summary>
    [JsonPropertyName("principal")]
    public required IReadOnlyList<string> Principal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A set of condition keys that you can use in key policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("condition")]
    public string? Condition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PoliciesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Effect.ValueEquals(other.Effect)
            && Action.ValueEquals(other.Action)
            && Principal.ValueEquals(other.Principal)
            && Condition.ValueEquals(other.Condition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Effect);
        hash.AddValue(Action);
        hash.AddValue(Principal);
        hash.AddValue(Condition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

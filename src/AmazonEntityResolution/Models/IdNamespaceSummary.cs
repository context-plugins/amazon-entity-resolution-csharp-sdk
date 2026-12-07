using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;
using AmazonEntityResolution.Models.Enums;

namespace AmazonEntityResolution.Models;

public record IdNamespaceSummary
{
    /// <summary>
    /// The name of the ID namespace.
    /// </summary>
    [JsonPropertyName("idNamespaceName")]
    public required string IdNamespaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ID namespace.
    /// </summary>
    [JsonPropertyName("idNamespaceArn")]
    public required string IdNamespaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An object which defines any additional configurations required by the ID mapping workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idMappingWorkflowProperties")]
    public IReadOnlyList<IdNamespaceIdMappingWorkflowMetadata>? IdMappingWorkflowProperties { get; init; }

    /// <summary>
    /// The type of ID namespace. There are two types: SOURCE and TARGET. The SOURCE contains configurations for sourceId data that will be processed in an ID mapping workflow. The TARGET contains a configuration of targetId which all sourceIds will resolve to.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeIdNamespaceSummary Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the ID namespace was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the ID namespace was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdNamespaceSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdNamespaceName.ValueEquals(other.IdNamespaceName)
            && IdNamespaceArn.ValueEquals(other.IdNamespaceArn)
            && Description.ValueEquals(other.Description)
            && IdMappingWorkflowProperties.ValueEquals(other.IdMappingWorkflowProperties)
            && Type.ValueEquals(other.Type)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdNamespaceName);
        hash.AddValue(IdNamespaceArn);
        hash.AddValue(Description);
        hash.AddValue(IdMappingWorkflowProperties);
        hash.AddValue(Type);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

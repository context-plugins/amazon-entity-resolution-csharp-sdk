using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record IdnamespacesRequestUpdateIdNamespace
{
    /// <summary>
    /// The description of the ID namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of InputSource objects, which have the fields InputSourceARN and SchemaName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputSourceConfig")]
    public IReadOnlyList<IdNamespaceInputSource>? InputSourceConfig { get; init; }

    /// <summary>
    /// Determines the properties of IdMappingWorkflow where this IdNamespace can be used as a Source or a Target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idMappingWorkflowProperties")]
    public IReadOnlyList<IdNamespaceIdMappingWorkflowProperties>? IdMappingWorkflowProperties { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. Entity Resolution assumes this role to access the resources defined in this IdNamespace on your behalf as part of a workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdnamespacesRequestUpdateIdNamespace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && InputSourceConfig.ValueEquals(other.InputSourceConfig)
            && IdMappingWorkflowProperties.ValueEquals(other.IdMappingWorkflowProperties)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(InputSourceConfig);
        hash.AddValue(IdMappingWorkflowProperties);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

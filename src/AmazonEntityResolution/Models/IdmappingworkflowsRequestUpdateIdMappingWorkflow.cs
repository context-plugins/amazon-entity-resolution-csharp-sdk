using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEntityResolution.Core.Extensions;
using AmazonEntityResolution.Core.Models;

namespace AmazonEntityResolution.Models;

public record IdmappingworkflowsRequestUpdateIdMappingWorkflow
{
    /// <summary>
    /// A description of the workflow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of InputSource objects, which have the fields InputSourceARN and SchemaName.
    /// </summary>
    [JsonPropertyName("inputSourceConfig")]
    public required IReadOnlyList<IdMappingWorkflowInputSource> InputSourceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of OutputSource objects, each of which contains fields outputS3Path and KMSArn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputSourceConfig")]
    public IReadOnlyList<IdMappingWorkflowOutputSource>? OutputSourceConfig { get; init; }

    [JsonPropertyName("idMappingTechniques")]
    public required IdMappingTechniques IdMappingTechniques
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incrementalRunConfig")]
    public IdMappingIncrementalRunConfig? IncrementalRunConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. Entity Resolution assumes this role to access Amazon Web Services resources on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdmappingworkflowsRequestUpdateIdMappingWorkflow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && InputSourceConfig.ValueEquals(other.InputSourceConfig)
            && OutputSourceConfig.ValueEquals(other.OutputSourceConfig)
            && IdMappingTechniques.ValueEquals(other.IdMappingTechniques)
            && IncrementalRunConfig.ValueEquals(other.IncrementalRunConfig)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(InputSourceConfig);
        hash.AddValue(OutputSourceConfig);
        hash.AddValue(IdMappingTechniques);
        hash.AddValue(IncrementalRunConfig);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
